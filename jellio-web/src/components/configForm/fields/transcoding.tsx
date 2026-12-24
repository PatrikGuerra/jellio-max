import type { FC } from 'react';
import type { UseFormReturn } from 'react-hook-form';
import type { ConfigFormType } from '@/components/configForm/formSchema.tsx';
import {
  defaultTranscodeMode,
  transcodeModes,
} from '@/components/configForm/transcodeMode';
import {
  FormControl,
  FormDescription,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from '@/components/ui/form.tsx';
import { Input } from '@/components/ui/input.tsx';
import { Select } from '@/components/ui/select.tsx';

const transcodeModeLabels = {
  Adaptive: 'Adaptive',
  Force: 'Always transcode',
  No: 'Never transcode',
} satisfies Record<(typeof transcodeModes)[number], string>;

interface Props {
  form: UseFormReturn<ConfigFormType>;
}

export const TranscodingFieldset: FC<Props> = ({ form }) => {
  return (
    <div className="space-y-2 rounded-lg border p-2">
      <h3 className="text-base font-medium">Transcoding (HLS streams)</h3>
      <p className="text-sm text-muted-foreground">
        Adaptive copies a stream when the player can decode it and transcodes it
        otherwise. "Never transcode" copies every stream, so a player that
        cannot decode it will fail.
      </p>
      {(
        [
          ['videoTranscodeMode', 'Video'],
          ['audioTranscodeMode', 'Audio'],
        ] as const
      ).map(([name, label]) => (
        <FormField
          key={name}
          control={form.control}
          name={name}
          render={({ field }) => (
            <FormItem className="flex items-center justify-between">
              <FormLabel className="font-normal">{label}</FormLabel>
              <FormControl>
                <Select
                  className="w-52"
                  name={field.name}
                  value={field.value ?? defaultTranscodeMode}
                  onChange={field.onChange}
                  onBlur={field.onBlur}
                >
                  {transcodeModes.map((mode) => (
                    <option key={mode} value={mode}>
                      {transcodeModeLabels[mode]}
                    </option>
                  ))}
                </Select>
              </FormControl>
            </FormItem>
          )}
        />
      ))}
      <FormField
        control={form.control}
        name="maxBitrateMbps"
        render={({ field }) => (
          <FormItem className="flex items-center justify-between">
            <div>
              <FormLabel className="font-normal">
                Maximum video bitrate (Mbps)
              </FormLabel>
              <FormDescription>
                Video above this bitrate is transcoded. 0 means no limit.
              </FormDescription>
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
};
