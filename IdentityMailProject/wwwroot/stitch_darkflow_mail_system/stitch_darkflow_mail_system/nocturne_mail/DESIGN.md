---
name: Nocturne Mail
colors:
  surface: '#0b1326'
  surface-dim: '#0b1326'
  surface-bright: '#31394d'
  surface-container-lowest: '#060e20'
  surface-container-low: '#131b2e'
  surface-container: '#171f33'
  surface-container-high: '#222a3d'
  surface-container-highest: '#2d3449'
  on-surface: '#dae2fd'
  on-surface-variant: '#c7c4d7'
  inverse-surface: '#dae2fd'
  inverse-on-surface: '#283044'
  outline: '#908fa0'
  outline-variant: '#464554'
  surface-tint: '#c0c1ff'
  primary: '#c0c1ff'
  on-primary: '#1000a9'
  primary-container: '#8083ff'
  on-primary-container: '#0d0096'
  inverse-primary: '#494bd6'
  secondary: '#ddb7ff'
  on-secondary: '#490080'
  secondary-container: '#6f00be'
  on-secondary-container: '#d6a9ff'
  tertiary: '#2fd9f4'
  on-tertiary: '#00363e'
  tertiary-container: '#008395'
  on-tertiary-container: '#000608'
  error: '#ffb4ab'
  on-error: '#690005'
  error-container: '#93000a'
  on-error-container: '#ffdad6'
  primary-fixed: '#e1e0ff'
  primary-fixed-dim: '#c0c1ff'
  on-primary-fixed: '#07006c'
  on-primary-fixed-variant: '#2f2ebe'
  secondary-fixed: '#f0dbff'
  secondary-fixed-dim: '#ddb7ff'
  on-secondary-fixed: '#2c0051'
  on-secondary-fixed-variant: '#6900b3'
  tertiary-fixed: '#a2eeff'
  tertiary-fixed-dim: '#2fd9f4'
  on-tertiary-fixed: '#001f25'
  on-tertiary-fixed-variant: '#004e5a'
  background: '#0b1326'
  on-background: '#dae2fd'
  surface-variant: '#2d3449'
typography:
  display:
    fontFamily: Inter
    fontSize: 48px
    fontWeight: '700'
    lineHeight: '1.1'
    letterSpacing: -0.02em
  headline-lg:
    fontFamily: Inter
    fontSize: 32px
    fontWeight: '600'
    lineHeight: '1.2'
    letterSpacing: -0.01em
  headline-lg-mobile:
    fontFamily: Inter
    fontSize: 24px
    fontWeight: '600'
    lineHeight: '1.2'
  headline-md:
    fontFamily: Inter
    fontSize: 20px
    fontWeight: '600'
    lineHeight: '1.4'
  body-lg:
    fontFamily: Inter
    fontSize: 18px
    fontWeight: '400'
    lineHeight: '1.6'
  body-md:
    fontFamily: Inter
    fontSize: 16px
    fontWeight: '400'
    lineHeight: '1.5'
  body-sm:
    fontFamily: Inter
    fontSize: 14px
    fontWeight: '400'
    lineHeight: '1.5'
  label-md:
    fontFamily: Geist
    fontSize: 14px
    fontWeight: '500'
    lineHeight: '1'
    letterSpacing: 0.02em
  label-sm:
    fontFamily: Geist
    fontSize: 12px
    fontWeight: '500'
    lineHeight: '1'
    letterSpacing: 0.05em
rounded:
  sm: 0.25rem
  DEFAULT: 0.5rem
  md: 0.75rem
  lg: 1rem
  xl: 1.5rem
  full: 9999px
spacing:
  base: 4px
  xs: 8px
  sm: 16px
  md: 24px
  lg: 32px
  xl: 48px
  gutter: 20px
  sidebar-width: 280px
  list-width: 400px
---

## Brand & Style
The design system centers on a sophisticated, high-end productivity experience designed for focus and clarity. It evokes a sense of calm through a deep "Midnight" aesthetic, reducing eye strain for long-form reading and correspondence.

The style is a hybrid of **Minimalism** and **Glassmorphism**. It utilizes translucency to provide spatial context without clutter. Visual interest is driven by subtle atmospheric gradients and high-precision typography rather than heavy ornamentation. The target audience includes professionals, creators, and power users who value an interface that feels both futuristic and dependable.

## Colors
This design system defaults to a **Dark Mode** environment. The palette is built on a foundation of deep navy and slate tones to create a sense of infinite depth.

- **Primary & Secondary:** A vibrant gradient of Indigo and Purple is used for primary actions and active states, representing movement and intelligence.
- **Surface & Background:** The background is near-black, while surfaces use slightly lighter navy-slates. 
- **Glass Effects:** Background blurs use a 40% opacity version of the neutral colors to create a "frosted" look.
- **Unread Accents:** A high-vibrancy Pink/Magenta is reserved exclusively for unread status indicators and urgent notifications to ensure immediate visual scanning.

## Typography
The system uses **Inter** for its neutral, highly legible character, ensuring long emails remain readable. For technical elements and labels, **Geist** is introduced to provide a crisp, developer-grade precision to the metadata (timestamps, file sizes, tags).

Headlines utilize tighter letter spacing and heavier weights to feel "locked-in" against the dark background. Body text maintains a generous line height to prevent the "halo effect" often seen with light text on dark backgrounds.

## Layout & Spacing
The layout follows a **three-pane fluid architecture**:
1. **Navigation Sidebar:** Fixed width (280px), using a glassmorphic background.
2. **Message List:** Semi-fluid (max 400px), containing individual mail cards.
3. **Reading Pane:** Fully fluid, expanding to fill the remaining viewport.

On **Mobile**, the system collapses into a single-pane view with a bottom navigation bar replacing the sidebar. On **Tablet**, the sidebar can be toggled to a collapsed icon-only state to maximize the reading area.

## Elevation & Depth
Depth is created through **Glassmorphism** and **Tonal Layers** rather than traditional drop shadows.

- **Level 1 (Base):** The main application background.
- **Level 2 (Sidebar/Cards):** Background blur (20px) with a 1px border at 10% opacity (white) to define the edges. This creates the "glass" look.
- **Level 3 (Active/Popovers):** Increased brightness of the background color and a subtle outer glow using the primary indigo color at 15% opacity.

Avoid solid black shadows; instead, use deep blue-tinted shadows to maintain the atmospheric feel of the design system.

## Shapes
The shape language is modern and approachable. 
- **Standard Elements:** Buttons and input fields use a `0.5rem` radius.
- **Containers:** Mail cards and sidebar menus use `1rem` (rounded-lg) to create a distinct separation from the viewport edges.
- **Indicators:** Small status dots (unread) and notification badges are perfectly circular (pill-shaped).

## Components

### Buttons
- **Primary:** High-contrast gradient (Primary to Secondary) with white text. 
- **Secondary:** Transparent background with a 1px border and subtle hover glass effect.
- **Icon Buttons:** Circular, low-opacity background that brightens on hover.

### Mail Cards
Cards are the core of the list view. They feature:
- 1px internal border for separation.
- Unread messages show a vibrant pink dot on the left.
- Hover states include a subtle increase in the glass blur intensity.

### Input Fields
Search bars and compose fields use a darker-than-background fill with a subtle "inner glow" border effect when focused.

### Navigation Icons
Use thin-stroke (2pt) linear icons. Active states should transition from linear to solid/filled icons with the primary color glow.

### Chips & Tags
Small, pill-shaped tags with low-opacity fills of the tertiary color (Cyan) to categorize threads without distracting from the subject line.