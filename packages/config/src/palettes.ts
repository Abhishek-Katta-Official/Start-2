export const palettes = {
  "light": {
    "colors": {
      "primary": "#18181B",
      "primaryDark": "#09090B",
      "primaryLight": "#F4F4F5",
      "gold": "#B4325E",
      "goldLight": "#FBEAF0",
      "background": "#FAFAF9",
      "surface": "#FFFFFF",
      "surfaceMuted": "#F5F5F4",
      "text": "#18181B",
      "mutedText": "#71717A",
      "border": "#E7E5E4",
      "onPrimary": "#FFFFFF",
      "onHero": "#FFFFFF",
      "success": "#15803D",
      "warning": "#B45309",
      "danger": "#B91C1C",
      "info": "#1D4ED8",
      "accentRose": "#A8325E",
      "accentPlum": "#6E3A8C",
      "accentSapphire": "#2F5D8C",
      "accentEmerald": "#2C7A6B",
      "accentAmber": "#B8742A",
      "accentRuby": "#9E2B3A"
    },
    "gradients": {
      "hero": {
        "colors": [
          "#09090B",
          "#3F3F46"
        ],
        "angle": 160
      },
      "gold": {
        "colors": [
          "#D0577F",
          "#B4325E"
        ],
        "angle": 135
      }
    },
    "shadows": {
      "card": {
        "boxShadow": "0px 1px 3px 0px rgba(24, 24, 27, 0.06)"
      },
      "raised": {
        "boxShadow": "0px 12px 32px -8px rgba(24, 24, 27, 0.16)"
      }
    }
  },
  "dark": {
    "colors": {
      "primary": "#F4F4F5",
      "primaryDark": "#FAFAFA",
      "primaryLight": "#26262C",
      "gold": "#E26A8F",
      "goldLight": "#3A1C28",
      "background": "#0E0E11",
      "surface": "#17171B",
      "surfaceMuted": "#1F1F24",
      "text": "#F4F4F5",
      "mutedText": "#A1A1AA",
      "border": "#2A2A31",
      "onPrimary": "#0E0E11",
      "onHero": "#FFFFFF",
      "success": "#4ADE80",
      "warning": "#FBBF24",
      "danger": "#F87171",
      "info": "#60A5FA",
      "accentRose": "#A8325E",
      "accentPlum": "#6E3A8C",
      "accentSapphire": "#2F5D8C",
      "accentEmerald": "#2C7A6B",
      "accentAmber": "#B8742A",
      "accentRuby": "#9E2B3A"
    },
    "gradients": {
      "hero": {
        "colors": [
          "#000000",
          "#27272A"
        ],
        "angle": 160
      },
      "gold": {
        "colors": [
          "#EE8DAB",
          "#E26A8F"
        ],
        "angle": 135
      }
    },
    "shadows": {
      "card": {
        "boxShadow": "0px 1px 2px 0px rgba(0, 0, 0, 0.4)"
      },
      "raised": {
        "boxShadow": "0px 16px 40px -8px rgba(0, 0, 0, 0.6)"
      }
    }
  }
} as const;
