import { cleanup, fireEvent, render, screen } from '@testing-library/react';
import { afterEach, describe, expect, it } from 'vitest';
import { AdvancedSettings } from './AdvancedSettings';

describe('AdvancedSettings', () => {
  afterEach(cleanup);

  it('should keep its content closed until the title is clicked', () => {
    render(
      <AdvancedSettings>
        <p>Transcoding settings</p>
      </AdvancedSettings>,
    );

    expect(screen.queryByText('Transcoding settings')).toBeNull();

    fireEvent.click(screen.getByRole('button', { name: 'Advanced' }));

    expect(screen.getByText('Transcoding settings')).not.toBeNull();
  });
});
