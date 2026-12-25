import type { FC } from 'react';
import { Button } from '@/components/ui/button.tsx';

export const settingsSections = [
  { id: 'general', label: 'General' },
  { id: 'libraries', label: 'Libraries' },
  { id: 'streams', label: 'Streams' },
  { id: 'series', label: 'Series' },
  { id: 'jellyseerr', label: 'Jellyseerr' },
  { id: 'install', label: 'Install' },
  { id: 'logs', label: 'Logs' },
] as const;

export type SettingsSectionId = (typeof settingsSections)[number]['id'];

interface Props {
  active: SettingsSectionId;
  onSelect: (id: SettingsSectionId) => void;
}

export const SectionNav: FC<Props> = ({ active, onSelect }) => (
  <nav
    aria-label="Settings sections"
    className="flex gap-1 overflow-x-auto md:w-40 md:shrink-0 md:flex-col"
  >
    {settingsSections.map(({ id, label }) => (
      <Button
        key={id}
        type="button"
        variant={id === active ? 'secondary' : 'ghost'}
        className="justify-start"
        aria-current={id === active ? 'page' : undefined}
        onClick={() => onSelect(id)}
      >
        {label}
      </Button>
    ))}
  </nav>
);
