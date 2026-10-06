// For the Tailwind CSS IntelliSense extension only: the pages load Tailwind v3 from the
// Play CDN, and the extension needs a config file to know which files use Tailwind.
/** @type {import('tailwindcss').Config} */
module.exports = {
  content: {
    relative: true,
    files: ['./**/*.html'],
  },
  darkMode: 'class',
};
