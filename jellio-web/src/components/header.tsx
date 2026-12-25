import type { FC } from 'react';
import { Github } from 'lucide-react';
import { ThemeToggle } from '@/components/themeToggle.tsx';

const repositoryUrl = 'https://github.com/PatrikGuerra/jellio-plus-plus';

const Header: FC = () => {
  return (
    <div className="flex h-12 items-center">
      <h1 className="text-2xl font-bold text-white">Jellio Max</h1>
      <div className="flex flex-1 items-center justify-end gap-2">
        <a
          href={repositoryUrl}
          target="_blank"
          rel="noopener noreferrer"
          aria-label="Jellio Max on GitHub"
          className="inline-flex items-center gap-1 rounded-md px-2 py-1 text-sm hover:bg-accent"
        >
          <Github className="h-4 w-4" />
          GitHub
        </a>
        <ThemeToggle />
      </div>
    </div>
  );
};

export default Header;
