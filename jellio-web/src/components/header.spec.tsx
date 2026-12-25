import { cleanup, render, screen } from '@testing-library/react';
import { afterEach, describe, expect, it } from 'vitest';
import Header from './header';

describe('Header', () => {
  afterEach(cleanup);

  it('should link to the GitHub repository in a new tab', () => {
    render(<Header />);

    const link = screen.getByRole('link', { name: /github/i });

    expect(link.getAttribute('href')).toBe(
      'https://github.com/PatrikGuerra/jellio-plus-plus',
    );
    expect(link.getAttribute('target')).toBe('_blank');
    expect(link.getAttribute('rel')).toContain('noopener');
  });
});
