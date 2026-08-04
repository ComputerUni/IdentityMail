---
name: Lumina Pulse
colors:
  surface: '#141218'
  surface-dim: '#141218'
  surface-bright: '#3b383e'
  surface-container-lowest: '#0f0d13'
  surface-container-low: '#1d1b20'
  surface-container: '#211f24'
  surface-container-high: '#2b292f'
  surface-container-highest: '#36343a'
  on-surface: '#e6e0e9'
  on-surface-variant: '#cbc4d2'
  inverse-surface: '#e6e0e9'
  inverse-on-surface: '#322f35'
  outline: '#948e9c'
  outline-variant: '#494551'
  surface-tint: '#cfbcff'
  primary: '#cfbcff'
  on-primary: '#381e72'
  primary-container: '#6750a4'
  on-primary-container: '#e0d2ff'
  inverse-primary: '#6750a4'
  secondary: '#cdc0e9'
  on-secondary: '#342b4b'
  secondary-container: '#4d4465'
  on-secondary-container: '#bfb2da'
  tertiary: '#e7c365'
  on-tertiary: '#3e2e00'
  tertiary-container: '#c9a74d'
  on-tertiary-container: '#503d00'
  error: '#ffb4ab'
  on-error: '#690005'
  error-container: '#93000a'
  on-error-container: '#ffdad6'
  primary-fixed: '#e9ddff'
  primary-fixed-dim: '#cfbcff'
  on-primary-fixed: '#22005d'
  on-primary-fixed-variant: '#4f378a'
  secondary-fixed: '#e9ddff'
  secondary-fixed-dim: '#cdc0e9'
  on-secondary-fixed: '#1f1635'
  on-secondary-fixed-variant: '#4b4263'
  tertiary-fixed: '#ffdf93'
  tertiary-fixed-dim: '#e7c365'
  on-tertiary-fixed: '#241a00'
  on-tertiary-fixed-variant: '#594400'
  background: '#141218'
  on-background: '#e6e0e9'
  surface-variant: '#36343a'
typography:
  display-lg:
    fontFamily: Inter
    fontSize: 48px
    fontWeight: '700'
    lineHeight: 56px
    letterSpacing: -0.02em
  headline-lg:
    fontFamily: Inter
    fontSize: 32px
    fontWeight: '600'
    lineHeight: 40px
    letterSpacing: -0.01em
  headline-lg-mobile:
    fontFamily: Inter
    fontSize: 24px
    fontWeight: '600'
    lineHeight: 32px
  headline-md:
    fontFamily: Inter
    fontSize: 24px
    fontWeight: '600'
    lineHeight: 32px
  body-lg:
    fontFamily: Inter
    fontSize: 18px
    fontWeight: '400'
    lineHeight: 28px
  body-md:
    fontFamily: Inter
    fontSize: 16px
    fontWeight: '400'
    lineHeight: 24px
  body-sm:
    fontFamily: Inter
    fontSize: 14px
    fontWeight: '400'
    lineHeight: 20px
  label-md:
    fontFamily: JetBrains Mono
    fontSize: 14px
    fontWeight: '500'
    lineHeight: 16px
    letterSpacing: 0.05em
  label-sm:
    fontFamily: JetBrains Mono
    fontSize: 12px
    fontWeight: '500'
    lineHeight: 14px
rounded:
  sm: 0.25rem
  DEFAULT: 0.5rem
  md: 0.75rem
  lg: 1rem
  xl: 1.5rem
  full: 9999px
spacing:
  unit: 8px
  container-margin-desktop: 32px
  container-margin-mobile: 16px
  gutter: 24px
  sidebar-width-expanded: 260px
  sidebar-width-collapsed: 72px
---

## Brand & Style
The design system is engineered for a high-performance messaging environment, balancing technical precision with a sophisticated aesthetic. It targets power users and administrators who require clarity during high-frequency communication.

The visual style is **Modern Glassmorphism** with a **Dark-First** foundation. It leverages deep charcoal and navy surfaces to reduce eye strain, while using vibrant gradients to denote activity and hierarchy. The interface feels lightweight and atmospheric, utilizing translucent layers and background blurs to maintain context across complex navigation structures. 

Key attributes:
- **Immersive:** Deep z-axis depth through layered transparency.
- **Role-Distinctive:** Clear visual bifurcation between User and Admin environments via accent shifts.
- **Precise:** Sharp contrasts and subtle borders to ensure structural integrity amidst soft glass effects.

## Colors
The palette is rooted in a "Deep Space" hierarchy. The primary background (#0F172A) provides a low-energy base, while the secondary surface (#1E293B) defines interactive containers.

**Role-Based Accents:**
- **User Role:** Uses an Indigo-to-Violet gradient for primary actions and active states.
- **Admin Role:** Switches to an Emerald-to-Cyan gradient to signal elevated permissions and system-level tools.

**Functional Colors:**
- **Surfaces:** Use 60-80% opacity on secondary colors with a 12px-20px backdrop blur for glass effects.
- **Borders:** Use a 10% white overlay on surface edges to create a "shimmer" effect that defines boundaries without heavy visual weight.

## Typography
This design system utilizes **Inter** for all primary UI and reading tasks due to its exceptional legibility in dark modes. For technical metadata, timestamps, and admin-specific logs, **JetBrains Mono** is employed to provide a "system-level" feel.

- **Headlines:** Should use high-weight (600+) with tighter letter spacing to maintain a compact, modern look.
- **Body:** Standardized at 16px for optimal readability. 14px is reserved for secondary metadata.
- **Contrast:** Ensure all text on glass surfaces maintains a minimum 4.5:1 contrast ratio by using white or high-brightness variants of the neutral slate colors.

## Layout & Spacing
The layout follows an **8px grid system**. It utilizes a hybrid approach: a fluid content area constrained by fixed-width functional bars.

- **Sidebar:** The primary navigation resides in a left-aligned sidebar. On desktop, it is persistent; on tablet, it collapses to icons only; on mobile, it becomes a bottom-sheet or full-screen overlay triggered by a hamburger menu.
- **Breakpoints:**
  - Mobile: < 768px (Single column, 16px margins).
  - Tablet: 768px - 1280px (Icon-sidebar, 24px margins).
  - Desktop: > 1280px (Full sidebar, 32px margins).
- **Messaging Flow:** The chat interface uses a "stretched-center" model, where the message list expands to fill the width but maintains a maximum readable measure of 800px.

## Elevation & Depth
Depth is expressed through **translucency levels** rather than traditional heavy shadows.

- **Level 0 (Base):** Solid #0F172A.
- **Level 1 (Cards/Sidebar):** #1E293B at 70% opacity with a 20px backdrop blur.
- **Level 2 (Modals/Popovers):** #1E293B at 90% opacity with a 40px backdrop blur and a 1px white border at 15% opacity.
- **Shadows:** Use a single, very large, very soft indigo or emerald-tinted shadow (30% opacity, 40px blur) for active floating elements to simulate a glow effect against the dark background.

## Shapes
The shape language is consistently "Rounded" (0.5rem base) to soften the technical nature of the dark theme.

- **Cards & Inputs:** 0.5rem (8px).
- **Avatars & Floating Action Buttons:** Full circle (pill-shaped).
- **Selection Indicators:** Use a 4px vertical bar with a 2px radius on the leading edge of sidebar items to indicate focus.

## Components
- **Sidebar:** Items use a transparent background by default. On hover, apply a 10% white tint. Active states use the role-specific gradient (Indigo/Violet for User, Emerald/Cyan for Admin) with a slight outer glow.
- **Buttons:** 
  - *Primary:* Full role-gradient, white text, 8px corner radius.
  - *Secondary:* Ghost style with a 1px border and role-colored text.
- **Cards (Messages):** Glassmorphic surfaces. "Self" messages use a low-opacity version of the role gradient; "Received" messages use the neutral secondary surface.
- **Input Fields:** Darker than the container (#0F172A). Focus state triggers a 1px solid border in the role-accent color and a subtle 4px outer glow.
- **Chips/Badges:** Small, high-contrast pills. Admin-only badges (e.g., "System", "Server") use the Cyan accent to stand out immediately from user badges.
- **Scrollbars:** Custom slim-width (4px), using the neutral slate color at 20% opacity, brightening to 50% on hover.