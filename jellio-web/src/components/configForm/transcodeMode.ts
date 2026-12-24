export const transcodeModes = ['Adaptive', 'Force', 'No'] as const;

export const defaultTranscodeMode =
  'Adaptive' satisfies (typeof transcodeModes)[number];
