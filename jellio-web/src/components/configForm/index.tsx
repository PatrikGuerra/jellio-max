import type { FC } from 'react';
import { useState } from 'react';
import { zodResolver } from '@hookform/resolvers/zod';
import { Save } from 'lucide-react';
import { useForm } from 'react-hook-form';
import { AdvancedSettings } from '@/components/configForm/AdvancedSettings';
import {
  SectionNav,
  type SettingsSectionId,
} from '@/components/configForm/SectionNav';
import {
  LibrariesField,
  ServerNameField,
  JellyseerrFieldset,
  PublicBaseUrlField,
  DeliveryModeField,
  EpisodeListField,
  SubtitlesFieldset,
  MaxResolutionField,
  TranscodingFieldset,
} from '@/components/configForm/fields';
import { formSchema } from '@/components/configForm/formSchema.tsx';
import { InstallUrlsContainer } from '@/components/configForm/installUrls/InstallUrlsContainer';
import { toServerConfig } from '@/components/configForm/serverConfig';
import { LogsViewer } from '@/components/logsViewer';
import { Button } from '@/components/ui/button.tsx';
import { Form } from '@/components/ui/form';
import { useConfigStorage } from '@/hooks/useConfigStorage';
import { saveConfigToServer } from '@/services/backendService';
import type { ServerInfo } from '@/types';

interface Props {
  serverInfo: ServerInfo;
}

const ConfigForm: FC<Props> = ({ serverInfo }) => {
  const [saving, setSaving] = useState(false);
  const [saved, setSaved] = useState(false);
  const [active, setActive] = useState<SettingsSectionId>('general');

  const form = useForm({
    resolver: zodResolver(formSchema),
    defaultValues: {
      serverName: serverInfo.serverName,
      libraries: [],
      sortOrders: {},
      jellyseerrEnabled: false,
      jellyseerrUrl: '',
      jellyseerrApiKey: '',
      publicBaseUrl: '',
      deliveryMode: 'HlsOnly',
      maxResolution: 'Original',
      videoTranscodeMode: 'Adaptive',
      audioTranscodeMode: 'Adaptive',
      maxBitrateMbps: 0,
      episodeList: 'Cinemeta',
      convertMovTextSubtitles: true,
      preferredSubtitleLanguages: '',
      showAllSubtitlesWhenNoneMatch: true,
      maxSubtitles: 0,
    },
  });

  const { saveConfig } = useConfigStorage(
    form,
    serverInfo.accessToken,
    serverInfo.libraries,
  );

  const serverName = form.watch('serverName');

  const handleSaveToServer = async () => {
    setSaving(true);
    setSaved(false);
    try {
      saveConfig();
      await saveConfigToServer({
        config: toServerConfig(form.getValues()),
        token: serverInfo.accessToken,
      });

      setSaved(true);
      setTimeout(() => setSaved(false), 2000);
    } catch (error) {
      console.error('Failed to save configuration:', error);
      alert('Failed to save configuration to server');
    } finally {
      setSaving(false);
    }
  };

  const section = (id: SettingsSectionId) =>
    id === active ? 'space-y-2' : 'hidden';

  return (
    <Form {...form}>
      <form className="flex flex-col gap-3 rounded-lg border p-2 md:flex-row">
        <SectionNav active={active} onSelect={setActive} />
        <div className="min-w-0 flex-1 space-y-2">
          <div className={section('general')}>
            <ServerNameField form={form} />
            <PublicBaseUrlField form={form} />
          </div>
          <div className={section('libraries')}>
            <LibrariesField
              form={form}
              serverName={serverName}
              libraries={serverInfo.libraries}
            />
          </div>
          <div className={section('streams')}>
            <DeliveryModeField form={form} />
            <MaxResolutionField form={form} />
            <SubtitlesFieldset form={form} />
            <AdvancedSettings>
              <TranscodingFieldset form={form} />
            </AdvancedSettings>
          </div>
          <div className={section('series')}>
            <EpisodeListField form={form} />
          </div>
          <div className={section('jellyseerr')}>
            <JellyseerrFieldset form={form} />
          </div>
          <div className={section('install')}>
            <InstallUrlsContainer form={form} serverInfo={serverInfo} />
          </div>
          <div className={section('logs')}>
            <LogsViewer accessToken={serverInfo.accessToken} />
          </div>
          <div className="sticky bottom-0 flex justify-center border-t bg-background p-3">
            <Button
              type="button"
              variant="outline"
              className="w-full max-w-md"
              onClick={() => void handleSaveToServer()}
              disabled={saving}
            >
              <Save className="mr-2 h-4 w-4" />
              {saved
                ? 'Saved to Jellyfin!'
                : saving
                  ? 'Saving...'
                  : 'Save Configuration to Jellyfin'}
            </Button>
          </div>
        </div>
      </form>
    </Form>
  );
};

export default ConfigForm;
