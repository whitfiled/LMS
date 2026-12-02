/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

export function getTooltipPosition(anchor) {
  const rectangle = anchor.getBoundingClientRect();
  return [rectangle.top + rectangle.height / 2, rectangle.right];
}
