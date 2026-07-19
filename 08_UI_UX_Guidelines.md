# Enterprise Hospital Management System
# 08 UI UX Guidelines

## Desktop Layout

- The application should use a stable desktop shell with persistent navigation, active module content, toolbar actions, and status information.
- High-frequency workflows should minimize screen changes and redundant data entry.
- Clinical and billing screens should emphasize accuracy, scannability, and confirmation of patient context.
- The current patient, visit, doctor, and module context should be visible wherever relevant.

Technical justification: Hospital staff need fast, low-error operation during live service delivery.

Maintainability consideration: A consistent shell enables modules to share navigation, permissions, notifications, and status behavior.

## Navigation

- Use module-based navigation with clear grouping for front desk, clinical, pharmacy, billing, inventory, reports, and administration.
- Navigation should respect RBAC and hide or disable unauthorized actions according to security policy.
- Users should be able to return to active work without losing context.

## Sidebar

- The sidebar should provide primary module access.
- It should support compact and expanded states for different screen sizes.
- Module labels must be business-friendly and consistent with documentation.
- Avoid excessive nesting that slows daily workflows.

## Toolbar

- Toolbars should contain context-specific actions such as create, save, refresh, print, export, approve, cancel, or search.
- Dangerous actions should require confirmation and clear reason capture where appropriate.
- Disabled actions should reflect permission, state, or validation constraints.

## Status Bar

- The status bar should show connection state, active user, selected hospital context, background activity, and important system notifications.
- Status messages should be concise and actionable.
- Technical failures should be understandable without exposing internal details.

## Dialogs

- Dialogs should be used for focused decisions, confirmations, short forms, and controlled workflows.
- Long workflows should use full pages or panels rather than deep dialog chains.
- Destructive actions must state consequence and request confirmation.
- Dialogs must be keyboard accessible.

## Forms

- Forms should group fields by business meaning.
- Required fields must be visually clear and validated before submission.
- Validation messages should state how to fix the problem.
- Patient identity fields should be handled carefully to reduce duplicate records.
- Clinical and financial forms should preserve draft state according to workflow policy.

## Tables

- Tables should support sorting, filtering, paging or virtualization, and clear empty states.
- Important statuses should use text plus visual treatment, not color alone.
- Dense operational tables should preserve readability through spacing, alignment, and stable columns.
- Row actions should be predictable and permission-aware.

## Typography

- Use readable desktop font sizes suitable for long daily use.
- Use typographic hierarchy sparingly for module title, section title, field label, and body content.
- Avoid oversized marketing-style text inside operational screens.
- Numeric and financial values should align consistently.

## Colors

- Use a restrained professional palette with clear semantic colors for success, warning, danger, information, and neutral states.
- Clinical safety and billing exceptions should be visually distinct.
- Color choices must satisfy contrast requirements.
- Do not rely on color alone to communicate state.

## Spacing

- Use consistent spacing tokens for forms, tables, panels, and dialogs.
- Prioritize information density without crowding.
- Keep related controls close and unrelated controls separated.
- Avoid nested card-heavy layouts in operational modules.

## Accessibility

- Support keyboard navigation for primary workflows.
- Provide visible focus indicators.
- Ensure text contrast and control sizes are suitable for extended use.
- Use clear labels and validation messages.
- Avoid time-limited interactions that cannot be extended or recovered.

## Keyboard Shortcuts

- Common commands should have consistent shortcuts where appropriate: search, save, refresh, print, close, new record, and navigation.
- Shortcuts must not conflict with standard Windows behavior.
- Shortcut availability should depend on active context and permissions.
- Keyboard behavior must be documented for training and support.

## Responsive Window Behaviour

- The desktop application should support common hospital workstation resolutions.
- Critical workflows must remain usable when the window is resized.
- Tables should adapt through column priority, scrolling, or responsive layout rules.
- Sidebars and secondary panels may collapse when horizontal space is limited.
- Text and controls must not overlap or truncate essential information without accessible alternatives.

