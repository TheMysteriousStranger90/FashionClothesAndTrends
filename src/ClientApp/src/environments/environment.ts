export const environment = {
  production: false,
  apiUrl: 'https://localhost:5001/api/',
  // Publishable test key: safe to ship to the browser. The secret key stays on the server.
  stripePublishableKey: 'pk_test_51MTi62FcLOHghxDePnGLffsIETFm4xnE3xUi6t6HwtMKBH5zAnBVkib1nAJ4Y2ZfLo0TRIwCCtYBInc9vTO4E65w00fj0HuSwg',
  hubUrl: 'https://localhost:5001/notify/',
  /** Hangfire dashboard: a page of the API, opened by a full navigation. */
  jobsUrl: 'https://localhost:5001/jobs',
};
