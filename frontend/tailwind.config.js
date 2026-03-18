/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ["./app/**/*.{js,jsx,ts,tsx}", "./components/**/*.{js,jsx,ts,tsx}"],
  presets: [require("nativewind/preset")],
  theme: {
    extend: {
      colors: {
        primary: "#1a1a2e",
        accent: "#4f46e5",
        surface: "#f8f8f8",
        muted: "#6b7280",
      },
    },
  },
  plugins: [],
};
