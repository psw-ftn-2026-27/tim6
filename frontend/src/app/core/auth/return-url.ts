// Where to go after logging in or registering: the page given as the returnUrl query
// parameter, or the home page. Only a path inside the application is accepted, so a link
// cannot send the user to another site.
export function pageAfterSignIn(returnUrl: string | undefined): string {
  return returnUrl?.startsWith('/') && !returnUrl.startsWith('//') ? returnUrl : '/';
}
