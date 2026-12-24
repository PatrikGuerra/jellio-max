export const maxResolutions = [
  'Original',
  'P2160',
  'P1440',
  'P1080',
  'P720',
] as const;

export const defaultMaxResolution =
  'Original' satisfies (typeof maxResolutions)[number];
