export const deliveryModes = ['HlsOnly', 'DirectAndHls', 'DirectOnly'] as const;

export const defaultDeliveryMode =
  'HlsOnly' satisfies (typeof deliveryModes)[number];
