# Authentication & Account Flows - Frontend Implementation

## Overview

This document describes the frontend implementation for authentication flows (login, register, logout) using React Hook Form, Zod validation, and React Query mutations.

---

## Pages Implemented

### 1. `/login` - Login Page

**Features**:
- Email and password form
- Zod validation
- React Hook Form integration
- Error handling
- Loading states
- Redirect to intended page after login
- Success message after registration
- Link to register page
- Link to forgot password (placeholder)

**Components**:
- `FormInput` - Accessible input component
- `FormButton` - Loading button component

---

### 2. `/register` - Registration Page

**Features**:
- Email, password, confirm password form
- Zod validation with password strength requirements
- Password strength indicator
- React Hook Form integration
- Error handling
- Loading states
- Redirect to login after successful registration
- Link to login page
- Terms and Privacy links

**Password Requirements**:
- Minimum 8 characters
- At least one uppercase letter
- At least one lowercase letter
- At least one number
- Passwords must match

---

### 3. `/logout` - Logout Page

**Features**:
- Automatic logout on page load
- Loading indicator
- Redirects to login after logout
- Clears all React Query cache

---

## Data Layer

### Zod Validation Schemas

**Location**: `src/lib/validations/auth-schemas.ts`

**Schemas**:
- `loginSchema` - Email and password validation
- `registerSchema` - Email, password, confirm password with password strength

**Validation Rules**:
- Email: Required, valid email format
- Password: Required, min 8 chars, mixed case, number
- Confirm Password: Must match password

---

### React Query Mutations

**useLogin** (`src/hooks/auth/use-login.ts`):
- Calls `authService.login()`
- Updates React Query cache with user data
- Redirects to intended page or dashboard
- Error logging

**useRegister** (`src/hooks/auth/use-register.ts`):
- Calls `authService.register()`
- Redirects to login with success message
- Error logging

**useLogout** (`src/hooks/auth/use-logout.ts`):
- Calls `authService.logout()`
- Clears React Query cache
- Redirects to login
- Error handling (clears state even on error)

---

## UI Components

### FormInput

**Location**: `src/components/forms/form-input.tsx`

**Features**:
- Accessible (ARIA labels, error messages)
- Error state styling
- Required indicator
- Forward ref support
- Type-safe props

---

### FormButton

**Location**: `src/components/forms/form-button.tsx`

**Features**:
- Loading state with spinner
- Primary/secondary variants
- Disabled state
- Type-safe props

---

### AuthLoadingIndicator

**Location**: `src/components/auth/auth-loading-indicator.tsx`

**Features**:
- Shows loading bar at top of page during auth initialization
- Fixed position
- Only visible when auth is loading

---

## Auth Flow

### Login Flow

1. User enters email and password
2. Form validates with Zod
3. `useLogin` mutation called
4. `authService.login()` called
5. Access token stored in sessionStorage
6. User data stored in sessionStorage
7. React Query cache updated
8. Redirect to intended page or dashboard

---

### Registration Flow

1. User enters email, password, confirm password
2. Form validates with Zod (password strength)
3. `useRegister` mutation called
4. `authService.register()` called
5. Success message shown
6. Redirect to login page

---

### Logout Flow

1. User navigates to `/logout` or clicks logout
2. `useLogout` mutation called
3. `authService.logout()` called
4. Access token cleared from sessionStorage
5. User data cleared from sessionStorage
6. React Query cache cleared
7. Redirect to login page

---

### Session Restoration

1. App loads
2. `AuthProvider` initializes
3. Checks for access token in sessionStorage
4. If token exists, calls `getCurrentUser()` to refresh permissions
5. If no token, tries silent refresh (HttpOnly cookie)
6. Sets `isInitialized` to true
7. Auth state available throughout app

---

## Routing & Redirects

### Redirect Logic

**After Login**:
- Checks `redirect` query param
- Defaults to `/dashboard`
- Preserves intended destination

**After Register**:
- Redirects to `/login?registered=true`
- Shows success message

**Protected Routes**:
- Middleware checks for access token
- Redirects to `/login?redirect={pathname}` if not authenticated

**Public Routes**:
- `/login` and `/register` redirect to `/dashboard` if already authenticated

---

## State Management

### AuthContext Updates

**On Login**:
- User data set in React Query cache
- `isAuthenticated` becomes true
- Permissions available via `hasPermission()`

**On Logout**:
- React Query cache cleared
- User data cleared
- `isAuthenticated` becomes false

**On App Load**:
- Checks for existing session
- Restores user data if token exists
- Refreshes permissions from `/me` endpoint

---

## Error Handling

### Form Validation Errors

- Displayed inline below inputs
- Zod validation messages
- Accessible (ARIA attributes)

### API Errors

- Displayed in error banner
- User-friendly messages
- Logged with correlation ID

### Network Errors

- Handled by React Query
- Retry logic configured
- User-friendly error messages

---

## Security Considerations

1. **HttpOnly Cookies**: Refresh token stored in HttpOnly cookie (backend)
2. **Access Token**: Stored in sessionStorage (in-memory)
3. **XSS Protection**: No sensitive data in localStorage
4. **CSRF Protection**: SameSite cookies
5. **Password Strength**: Enforced via Zod validation
6. **Auto Refresh**: Token refresh on 401 errors

---

## Accessibility

### Form Inputs

- Proper labels
- ARIA attributes
- Error messages linked to inputs
- Required indicators
- Keyboard navigation

### Error Messages

- Visible to screen readers
- Clear and descriptive
- Associated with form fields

---

## Usage Examples

### Using Login Mutation

```tsx
const loginMutation = useLogin();

const onSubmit = (data: LoginFormData) => {
  loginMutation.mutate(data);
};
```

### Using Register Mutation

```tsx
const registerMutation = useRegister();

const onSubmit = (data: RegisterFormData) => {
  registerMutation.mutate(data);
};
```

### Using Logout

```tsx
const logoutMutation = useLogout();

const handleLogout = () => {
  logoutMutation.mutate();
};
```

---

## Configuration

### Dependencies Added

- `react-hook-form` - Form state management
- `@hookform/resolvers` - Zod resolver for React Hook Form

---

## Summary

### Key Features:
- ✅ **Login Page**: Email/password form with validation
- ✅ **Register Page**: Full registration form with password strength
- ✅ **Logout Page**: Automatic logout and redirect
- ✅ **Zod Validation**: Type-safe form validation
- ✅ **React Hook Form**: Efficient form handling
- ✅ **React Query Mutations**: Optimistic updates
- ✅ **Error Handling**: Comprehensive error states
- ✅ **Loading States**: Visual feedback during operations
- ✅ **Redirect Logic**: Preserves intended destinations
- ✅ **Session Restoration**: Auto-restore on app load
- ✅ **Accessibility**: ARIA labels, keyboard navigation
- ✅ **Security**: HttpOnly cookies, password strength

### Benefits:
- **User Experience**: Smooth, intuitive auth flows
- **Security**: Strong password requirements, secure token storage
- **Accessibility**: Screen reader friendly, keyboard navigable
- **Type Safety**: Full TypeScript + Zod validation
- **Error Handling**: Clear, user-friendly error messages
- **Performance**: Optimistic updates, efficient re-renders

---

**Ready for Testing**: Authentication flows are complete and ready for user testing.


