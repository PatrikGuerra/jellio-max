import type { FC } from 'react';
import type { UseFormReturn } from 'react-hook-form';
import {
  defaultEpisodeList,
  episodeLists,
} from '@/components/configForm/episodeList';
import type { ConfigFormType } from '@/components/configForm/formSchema.tsx';
import {
  FormControl,
  FormDescription,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from '@/components/ui/form.tsx';
import { Select } from '@/components/ui/select.tsx';

const episodeListLabels = {
  Cinemeta: 'Cinemeta (IMDb)',
  Jellyfin: 'Jellyfin',
} satisfies Record<(typeof episodeLists)[number], string>;

interface Props {
  form: UseFormReturn<ConfigFormType>;
}

export const EpisodeListField: FC<Props> = ({ form }) => {
  return (
    <FormField
      control={form.control}
      name="episodeList"
      render={({ field }) => (
        <FormItem className="flex items-center justify-between rounded-lg border p-2">
          <div>
            <FormLabel className="text-base">Episode list</FormLabel>
            <FormDescription>
              Cinemeta uses IMDb's episode list, so other addons (subtitles,
              other stream addons) work with your series. Episodes that IMDb
              numbers differently from Jellyfin are still found. Jellyfin shows
              your own seasons, numbering and episode thumbnails, but other
              addons do not recognize those series and Stremio tracks their
              watch progress separately. Remove and add the addon in Stremio
              after changing this.
            </FormDescription>
          </div>
          <FormControl>
            <Select
              className="w-52"
              name={field.name}
              value={field.value ?? defaultEpisodeList}
              onChange={field.onChange}
              onBlur={field.onBlur}
            >
              {episodeLists.map((source) => (
                <option key={source} value={source}>
                  {episodeListLabels[source]}
                </option>
              ))}
            </Select>
          </FormControl>
          <FormMessage />
        </FormItem>
      )}
    />
  );
};
