import type { FC } from 'react';
import type { UseFormReturn } from 'react-hook-form';
import type { ConfigFormType } from '@/components/configForm/formSchema.tsx';
import { Checkbox } from '@/components/ui/checkbox.tsx';
import {
  FormControl,
  FormDescription,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from '@/components/ui/form.tsx';
import { Input } from '@/components/ui/input.tsx';
import { Label } from '@/components/ui/label.tsx';

interface Props {
  form: UseFormReturn<ConfigFormType>;
}

export const SubtitlesFieldset: FC<Props> = ({ form }) => (
  <div className="space-y-2 rounded-lg border p-2">
    <Label className="text-base">Subtitles</Label>
    <FormField
      control={form.control}
      name="convertMovTextSubtitles"
      render={({ field }) => (
        <FormItem className="flex items-center justify-between py-2">
          <div>
            <FormLabel>Offer subtitles of MP4 files</FormLabel>
            <FormDescription>
              Jellyfin converts them to SRT when Stremio asks. The first request
              for a big file can take some time.
            </FormDescription>
          </div>
          <FormControl>
            <Checkbox checked={field.value} onCheckedChange={field.onChange} />
          </FormControl>
          <FormMessage />
        </FormItem>
      )}
    />
    <FormField
      control={form.control}
      name="preferredSubtitleLanguages"
      render={({ field }) => (
        <FormItem className="flex flex-col">
          <FormLabel>Preferred languages</FormLabel>
          <FormControl>
            <Input
              placeholder="por, eng"
              {...field}
              value={field.value ?? ''}
            />
          </FormControl>
          <FormDescription className="text-xs">
            Language codes separated by commas, in the order you want them (for
            example "por, eng"; "pt-BR" and "en" work too). Empty offers every
            subtitle. Only subtitles in these languages are offered.
          </FormDescription>
          <FormMessage />
        </FormItem>
      )}
    />
    <FormField
      control={form.control}
      name="showAllSubtitlesWhenNoneMatch"
      render={({ field }) => (
        <FormItem className="flex items-center justify-between py-2">
          <div>
            <FormLabel>Offer every subtitle when none matches</FormLabel>
            <FormDescription>
              Turn it off to offer no subtitle when the file has none of your
              languages.
            </FormDescription>
          </div>
          <FormControl>
            <Checkbox checked={field.value} onCheckedChange={field.onChange} />
          </FormControl>
          <FormMessage />
        </FormItem>
      )}
    />
    <FormField
      control={form.control}
      name="maxSubtitles"
      render={({ field }) => (
        <FormItem className="flex items-center justify-between">
          <div>
            <FormLabel>Most subtitles per video</FormLabel>
            <FormDescription>0 means no limit.</FormDescription>
          </div>
          <FormControl>
            <Input
              className="w-24"
              type="number"
              min={0}
              name={field.name}
              value={field.value ?? 0}
              onChange={(event) => field.onChange(Number(event.target.value))}
              onBlur={field.onBlur}
            />
          </FormControl>
          <FormMessage />
        </FormItem>
      )}
    />
  </div>
);
