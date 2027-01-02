import { defaultDeliveryMode } from '@/components/configForm/deliveryMode';
import { defaultEpisodeList } from '@/components/configForm/episodeList';
import type { ConfigFormType } from '@/components/configForm/formSchema';
import { defaultMaxResolution } from '@/components/configForm/maxResolution';
import { defaultTranscodeMode } from '@/components/configForm/transcodeMode';
import { stripTrailingSlash } from '@/lib/utils';
import type { SaveConfigData } from '@/services/backendService';

export const toServerConfig = (values: ConfigFormType) => ({
  jellyseerrEnabled: values.jellyseerrEnabled ?? false,
  jellyseerrUrl: stripTrailingSlash(values.jellyseerrUrl ?? ''),
  jellyseerrApiKey: values.jellyseerrApiKey ?? '',
  publicBaseUrl: stripTrailingSlash(values.publicBaseUrl ?? ''),
  deliveryMode: values.deliveryMode ?? defaultDeliveryMode,
  maxResolution: values.maxResolution ?? defaultMaxResolution,
  videoTranscodeMode: values.videoTranscodeMode ?? defaultTranscodeMode,
  audioTranscodeMode: values.audioTranscodeMode ?? defaultTranscodeMode,
  maxBitrateMbps: values.maxBitrateMbps ?? 0,
  episodeList: values.episodeList ?? defaultEpisodeList,
  convertMovTextSubtitles: values.convertMovTextSubtitles ?? true,
  preferredSubtitleLanguages: (values.preferredSubtitleLanguages ?? '').trim(),
  showAllSubtitlesWhenNoneMatch: values.showAllSubtitlesWhenNoneMatch ?? true,
  maxSubtitles: values.maxSubtitles ?? 0,
  selectedLibraries: values.libraries.map((library) =>
    library.key.replace(/-/g, ''),
  ),
  catalogSortOrders: Object.entries(values.sortOrders ?? {}).map(
    ([libraryId, sortOrder]) => ({ libraryId, sortOrder }),
  ),
});

export const sortOrdersFromServer = (
  catalogSortOrders: NonNullable<SaveConfigData['catalogSortOrders']>,
) =>
  Object.fromEntries(
    catalogSortOrders.map(({ libraryId, sortOrder }) => [libraryId, sortOrder]),
  );
