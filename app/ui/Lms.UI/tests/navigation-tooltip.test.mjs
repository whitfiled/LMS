/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

import assert from "node:assert/strict";
import test from "node:test";
import { getTooltipPosition } from "../wwwroot/js/navigation-tooltip.js";

test("positions the tooltip at the center and right edge of its navigation item", () => {
  const anchor = { getBoundingClientRect: () => ({ top: 100, right: 84, height: 50 }) };

  assert.deepEqual(getTooltipPosition(anchor), [125, 84]);
});
