# Page Design – KFA Employee Portal (Desktop-first)

## Global Styles (Design Tokens + Theming)
**Approach**: Desktop-first layout with responsive adjustments at 992px and 768px (Bootstrap breakpoints). Use CSS variables for all colors and spacing.

### Theme tokens (CSS variables)
- `--color-bg`, `--color-surface`, `--color-surface-2`
- `--color-text`, `--color-text-muted`
- `--color-primary`, `--color-primary-hover`, `--color-link`
- `--color-border`, `--color-focus`
- `--color-success`, `--color-warning`, `--color-danger`

### Light palette (initial)
- Background: `#ffffff`
- Surface: `#f8f9fa`
- Text: `#212529`
- Muted text: `#6c757d`
- Primary: `#1b6ec2`
- Primary hover/border: `#1861ac`
- Link: `#0077cc`
- Border: `#e5e5e5`
- Focus: `#258cfb`

### Dark palette (initial)
- Background: `#0f172a`
- Surface: `#111827`
- Surface-2: `#1f2937`
- Text: `#e5e7eb`
- Muted text: `#9ca3af`
- Primary: `#3b82f6`
- Primary hover: `#2563eb`
- Link: `#60a5fa`
- Border: `#334155`
- Focus: `#93c5fd`

### Component behavior
- Buttons: Primary uses `--color-primary`; hover uses `--color-primary-hover`; disabled uses reduced opacity.
- Links: Default uses `--color-link`; underline on hover.
- Forms: Inline validation messages + summary; focus ring uses `--color-focus`.
- Tables: Sticky header on wide screens; zebra rows on hover for scanability.

## 1) Sign-in & Account Recovery
### Layout
Centered auth card (max-width 420px) on a full-height background; footer links below card.

### Meta Information
- Title: “Sign in – KFA Employee Portal”
- Description: “Secure sign-in to KFA Employee Portal.”

### Page Structure
- Header: KFA logo + system name.
- Auth card: login form.
- Secondary actions: “Forgot password”, “Contact support”.

### Sections & Components
- Login form: username/email, password, remember-me, submit.
- Validation: field-level + summary; lockout message.
- Forgot password: email/username input, submit, confirmation state.

## 2) Dashboard (Role-based Home)
### Layout
App shell: left sidebar navigation + top bar + main content area (CSS Grid: sidebar fixed 280px, content auto).

### Meta Information
- Title: “Dashboard – KFA Employee Portal”
- Description: “Your tasks, alerts, and quick actions.”

### Page Structure
- Top bar: breadcrumb (optional), global search, notifications bell, user menu.
- Main: widget grid.

### Sections & Components
- Alerts widget: contract expiry, probation, license/cert reminders, appraisal deadlines.
- Tasks widget: assigned tasks with due dates and status.
- Announcements widget: circulars/notices feed.
- Quick actions: Apply leave, Create employee (HR), Upload document (HR), View reports.
- User menu: Theme toggle (Light/Dark), password change link, sign out.

## 3) Employees
### Layout
Split layout: directory list (left) + details panel (right) on desktop; stacked on smaller screens.

### Meta Information
- Title: “Employees – KFA Employee Portal”
- Description: “Search employees and manage profiles.”

### Page Structure
- Filters bar: branch/department/division/section/grade/employment type.
- Results table: pagination + sortable columns.
- Profile view: tabbed sections.

### Sections & Components
- Directory table: employee no, name, branch, department, position, status.
- Profile tabs:
  - Overview: photo, key identifiers.
  - Personal & contacts: next-of-kin, dependents, beneficiaries.
  - Employment: org assignment + reporting line + effective dates.
  - Qualifications: education/work/certifications.
  - History: effective-dated change log.
- Actions (role-gated): create/edit employee, initiate transfer/exit, upload profile photo.

## 4) Workflows
### Layout
Dashboard-style module landing with workflow tiles; each tile opens a list + detail drawer.

### Meta Information
- Title: “Workflows – KFA Employee Portal”
- Description: “Manage HR and employee workflows with approvals.”

### Page Structure
- Module tabs/tiles: Leave, Attendance, Contracts, Performance, Training, Transfers, Exit, Cases.
- Each module: list (filters + status) + detail view (form + timeline).

### Sections & Components
- Common list features: status filters, date range, org filters, “My requests” vs “To approve”.
- Common detail features: workflow timeline, comments, attachments, approve/reject actions.
- Leave: apply form, balance display, ledger.
- Attendance: shift roster view, exceptions queue.
- Contracts: expiry dashboard + renewal actions.
- Performance: appraisal cycle list + submissions.
- Training: requests + planned/underway/completed.
- Transfers/Exit: checklist UI (wizard-like).
- Cases: confidentiality badge + restricted access messaging.

## 5) Documents
### Layout
Two-pane library: categories/tree (left) + document table (right); preview drawer for supported formats.

### Meta Information
- Title: “Documents – KFA Employee Portal”
- Description: “Secure employee files and correspondence.”

### Page Structure
- Category navigation: contracts, letters, certificates, appraisals, disciplinary.
- Document table: name, employee, category, version, created date, confidentiality.

### Sections & Components
- Upload modal: category, employee (if needed), confidentiality, file select.
- Versioning: upload new version; show version history.
- Downloads: role-gated; watermark option for audit retrieval.
- Audit trail snippet: show last downloaded/modified metadata.

## 6) Reports & Analytics
### Layout
Report catalog (cards) + report runner panel; results appear in table with export actions.

### Meta Information
- Title: “Reports – KFA Employee Portal”
- Description: “Operational reports, exports, and dashboards.”

### Sections & Components
- Catalog: Headcount, Productivity, Overtime, Absenteeism, Compliance, Payroll exports.
- Filters: org dimensions + date range.
- Results: paginated table + chart summary where relevant.
- Exports: PDF/Excel/CSV (role-gated).
- Audit logs viewer: filter by user/action/date/entity.

## 7) Administration
### Layout
Tabbed admin console with a left sub-navigation and a right work area.

### Meta Information
- Title: “Administration – KFA Employee Portal”
- Description: “Master data, policies, permissions, and integrations.”

### Sections & Components
- Master data management: CRUD for branch/department/division/section/position/grade + calendars/holidays.
- Policies: leave policies, approval routing, alert thresholds.
- Roles & permissions: role assignment, policy toggles, confidentiality access rules.
- Integrations: ATS import config, payroll export config + sync status, notification gateways, optional signing/survey links.
- Safeguards: confirmation dialogs for sensitive actions; full audit logging.
