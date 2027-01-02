import { describe, expect, it } from 'vitest';
import { toServerConfig } from './serverConfig';

describe('toServerConfig', () => {
  it('should send the settings the way the config page always did', () => {
    const serverConfig = toServerConfig({
      serverName: 'srv',
      libraries: [
        {
          key: 'aabbccdd-1122-3344-eeff-00112233aabb',
          name: 'Movies',
          type: 'movies',
        },
      ],
      jellyseerrEnabled: true,
      jellyseerrUrl: 'https://jellyseerr.example.com/',
      publicBaseUrl: 'https://jellyfin.example.com//',
    });

    expect(serverConfig).toMatchObject({
      jellyseerrEnabled: true,
      jellyseerrUrl: 'https://jellyseerr.example.com',
      jellyseerrApiKey: '',
      publicBaseUrl: 'https://jellyfin.example.com',
      selectedLibraries: ['aabbccdd11223344eeff00112233aabb'],
    });
  });

  it('should deliver HLS only unless another delivery mode is chosen', () => {
    const base = { serverName: 'srv', libraries: [] };

    expect(toServerConfig(base).deliveryMode).toBe('HlsOnly');
    expect(
      toServerConfig({ ...base, deliveryMode: 'DirectOnly' }).deliveryMode,
    ).toBe('DirectOnly');
  });

  it('should not cap the HLS resolution unless one is chosen', () => {
    const base = { serverName: 'srv', libraries: [] };

    expect(toServerConfig(base).maxResolution).toBe('Original');
    expect(
      toServerConfig({ ...base, maxResolution: 'P720' }).maxResolution,
    ).toBe('P720');
  });

  it('should not transcode differently unless a mode is chosen', () => {
    const base = { serverName: 'srv', libraries: [] };

    expect(toServerConfig(base)).toMatchObject({
      videoTranscodeMode: 'Adaptive',
      audioTranscodeMode: 'Adaptive',
      maxBitrateMbps: 0,
    });
    expect(
      toServerConfig({
        ...base,
        videoTranscodeMode: 'Force',
        maxBitrateMbps: 8,
      }),
    ).toMatchObject({
      videoTranscodeMode: 'Force',
      maxBitrateMbps: 8,
    });
  });

  it('should keep the Cinemeta episode list unless Jellyfin is chosen', () => {
    const base = { serverName: 'srv', libraries: [] };

    expect(toServerConfig(base).episodeList).toBe('Cinemeta');
    expect(
      toServerConfig({ ...base, episodeList: 'Jellyfin' }).episodeList,
    ).toBe('Jellyfin');
  });

  it('should keep every subtitle unless a language or a limit is chosen', () => {
    const base = { serverName: 'srv', libraries: [] };

    expect(toServerConfig(base)).toMatchObject({
      convertMovTextSubtitles: true,
      preferredSubtitleLanguages: '',
      showAllSubtitlesWhenNoneMatch: true,
      maxSubtitles: 0,
    });
    expect(
      toServerConfig({
        ...base,
        preferredSubtitleLanguages: ' por, eng ',
        maxSubtitles: 5,
      }),
    ).toMatchObject({
      preferredSubtitleLanguages: 'por, eng',
      maxSubtitles: 5,
    });
  });

  it('should send the sort order chosen for every library, also for disabled ones', () => {
    const serverConfig = toServerConfig({
      serverName: 'srv',
      libraries: [],
      sortOrders: {
        aabbccdd11223344eeff00112233aabb: 'ReleaseDate',
        '11223344556677889900aabbccddeeff': 'Name',
      },
    });

    expect(serverConfig.catalogSortOrders).toEqual([
      {
        libraryId: 'aabbccdd11223344eeff00112233aabb',
        sortOrder: 'ReleaseDate',
      },
      { libraryId: '11223344556677889900aabbccddeeff', sortOrder: 'Name' },
    ]);
  });
});
