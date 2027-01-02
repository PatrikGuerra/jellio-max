import type { FC, ReactNode } from 'react';
import {
  Accordion,
  AccordionContent,
  AccordionItem,
  AccordionTrigger,
} from '@/components/ui/accordion.tsx';

interface Props {
  children: ReactNode;
}

// Settings that most people never change stay closed, so the basic page stays short.
export const AdvancedSettings: FC<Props> = ({ children }) => (
  <Accordion type="single" collapsible className="rounded-lg border px-2">
    <AccordionItem value="advanced" className="border-b-0">
      <AccordionTrigger>Advanced</AccordionTrigger>
      <AccordionContent>{children}</AccordionContent>
    </AccordionItem>
  </Accordion>
);
