/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

export function applyBrandingColors(colors) {
  const entries = Object.entries(colors);

  for (const [name, value] of entries) {
    if (!/^[a-z][a-z0-9-]*$/.test(name) || typeof value !== "string" ||
        (value !== "none" && !CSS.supports("color", value))) {
      throw new TypeError("Invalid branding color.");
    }
  }

  for (const [name, value] of entries) {
    document.documentElement.style.setProperty(`--${name}`, value);
  }
}
