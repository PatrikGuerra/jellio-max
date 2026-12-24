import type { FC } from 'react';
import type { UseFormReturn } from 'react-hook-form';
import {
  defaultDeliveryMode,
  deliveryModes,
} from '@/components/configForm/deliveryMode';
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

const deliveryModeLabels = {
  HlsOnly: 'HLS only',
  DirectAndHls: 'Original file + HLS',
  DirectOnly: 'Original file only',
} satisfies Record<(typeof deliveryModes)[number], string>;

interface Props {
  form: UseFormReturn<ConfigFormType>;
}

export const DeliveryModeField: FC<Props> = ({ form }) => {
  return (
    <FormField
      control={form.control}
      name="deliveryMode"
      render={({ field }) => (
        <FormItem className="flex items-center justify-between rounded-lg border p-2">
          <div>
            <FormLabel className="text-base">Stream delivery</FormLabel>
            <FormDescription>
              "Original file" plays the file as it is, with every audio and
              subtitle track, so the player can switch between them. Some
              devices cannot play every file directly, so keep HLS as a fallback
              unless you know yours can.
            </FormDescription>
          </div>
          <FormControl>
            <Select
              className="w-52"
              name={field.name}
              value={field.value ?? defaultDeliveryMode}
              onChange={field.onChange}
              onBlur={field.onBlur}
            >
              {deliveryModes.map((mode) => (
                <option key={mode} value={mode}>
                  {deliveryModeLabels[mode]}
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
