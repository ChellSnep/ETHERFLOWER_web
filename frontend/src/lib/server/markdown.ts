import MarkdownIt from 'markdown-it';

// html: false – surowy HTML wpisany w treści artykułu jest zamieniany na tekst, więc treść z bazy
// nie może wstrzyknąć skryptu (XSS). markdown-it dodatkowo odrzuca odnośniki typu javascript:.
const md = new MarkdownIt({ html: false, linkify: true, typographer: true, quotes: '„”‚’' });

export const renderMarkdown = (source: string): string => md.render(source);
