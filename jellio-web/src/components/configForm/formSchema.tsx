import { z } from 'zod';
import { catalogSortOrders } from '@/components/configForm/catalogSortOrder';
import { deliveryModes } from '@/components/configForm/deliveryMode';
import { episodeLists } from '@/components/configForm/episodeList';
import { maxResolutions } from '@/components/configForm/maxResolution';
import { transcodeModes } from '@/components/configForm/transcodeMode';

export const formSchema = z.object({
  serverName: z.string(),
  libraries: z.array(
    z.object({
      key: z.string(),
      name: z.string(),
      type: z.string(),
    }),
  ),
  sortOrders: z.record(z.string(), z.enum(catalogSortOrders)).default({}),
  jellyseerrEnabled: z.boolean().default(false),
  jellyseerrUrl: z.string().url().or(z.literal('')).default(''),
  jellyseerrApiKey: z.string().default(''),
  publicBaseUrl: z.string().url().or(z.literal('')).default(''),
  deliveryMode: z.enum(deliveryModes).default('HlsOnly'),
  maxResolution: z.enum(maxResolutions).default('Original'),
  videoTranscodeMode: z.enum(transcodeModes).default('Adaptive'),
  audioTranscodeMode: z.enum(transcodeModes).default('Adaptive'),
  maxBitrateMbps: z.number().int().min(0).default(0),
  episodeList: z.enum(episodeLists).default('Cinemeta'),
  convertMovTextSubtitles: z.boolean().default(true),
  preferredSubtitleLanguages: z.string().default(''),
  showAllSubtitlesWhenNoneMatch: z.boolean().default(true),
  maxSubtitles: z.number().int().min(0).default(0),
});

export type ConfigFormType = z.input<typeof formSchema>;
