export const episodeLists = ['Cinemeta', 'Jellyfin'] as const;

export const defaultEpisodeList =
  'Cinemeta' satisfies (typeof episodeLists)[number];
