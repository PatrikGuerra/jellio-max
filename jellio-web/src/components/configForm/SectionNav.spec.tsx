import { cleanup, fireEvent, render, screen } from '@testing-library/react';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { SectionNav, settingsSections } from './SectionNav';

describe('SectionNav', () => {
  afterEach(cleanup);

  it('should list every section and mark the active one as the current page', () => {
    render(<SectionNav active="streams" onSelect={vi.fn()} />);

    expect(screen.getAllByRole('button')).toHaveLength(settingsSections.length);
    expect(
      screen
        .getByRole('button', { name: 'Streams' })
        .getAttribute('aria-current'),
    ).toBe('page');
    expect(
      screen
        .getByRole('button', { name: 'Series' })
        .getAttribute('aria-current'),
    ).toBeNull();
  });

  it('should report the section that was clicked', () => {
    const onSelect = vi.fn();
    render(<SectionNav active="general" onSelect={onSelect} />);

    fireEvent.click(screen.getByRole('button', { name: 'Jellyseerr' }));

    expect(onSelect).toHaveBeenCalledWith('jellyseerr');
  });
});
