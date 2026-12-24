import type { FC } from 'react';
import type { UseFormReturn } from 'react-hook-form';
import type { ConfigFormType } from '@/components/configForm/formSchema.tsx';
import {
  defaultMaxResolution,
  maxResolutions,
} from '@/components/configForm/maxResolution';
import {
  FormControl,
  FormDescription,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from '@/components/ui/form.tsx';
import { Select } from '@/components/ui/select.tsx';

const maxResolutionLabels = {
  Original: 'Original',
  P2160: '4K (2160p)',
  P1440: '1440p',
  P1080: '1080p',
  P720: '720p',
} satisfies Record<(typeof maxResolutions)[number], string>;

interface Props {
  form: UseFormReturn<ConfigFormType>;
}

export const MaxResolutionField: FC<Props> = ({ form }) => {
  return (
    <FormField
      control={form.control}
      name="maxResolution"
      render={({ field }) => (
        <FormItem className="flex items-center justify-between rounded-lg border p-2">
          <div>
            <FormLabel className="text-base">Maximum HLS resolution</FormLabel>
            <FormDescription>
              Caps the height of the HLS streams. Jellyfin scales the video down
              when the source is taller. The original file stream is not
              affected.
            </FormDescription>
          </div>
          <FormControl>
            <Select
              className="w-52"
              name={field.name}
              value={field.value ?? defaultMaxResolution}
              onChange={field.onChange}
              onBlur={field.onBlur}
            >
              {maxResolutions.map((resolution) => (
                <option key={resolution} value={resolution}>
                  {maxResolutionLabels[resolution]}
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
