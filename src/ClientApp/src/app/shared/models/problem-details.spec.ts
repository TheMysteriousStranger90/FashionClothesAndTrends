import { ApiError } from './problem-details';

describe('ApiError.fromResponse', () => {
  it('reads field errors from a validation problem', () => {
    const error = ApiError.fromResponse(400, {
      status: 400,
      title: 'One or more validation errors occurred.',
      code: 'validation-failed',
      errors: { Email: ['Email is required'], Password: ['Too short'] }
    }, 'fallback');

    expect(error.isValidation).toBe(true);
    expect(error.fieldErrors['Email']).toEqual(['Email is required']);
    expect(error.allMessages).toEqual(['Email is required', 'Too short']);
  });

  it('keeps the business code, detail and message list', () => {
    const error = ApiError.fromResponse(400, {
      status: 400,
      detail: 'Registration failed.',
      code: 'account.registration-failed',
      errors: ['Passwords must have a digit.'],
      traceId: '00-abc'
    }, 'fallback');

    expect(error.code).toBe('account.registration-failed');
    expect(error.message).toBe('Registration failed.');
    expect(error.allMessages).toEqual(['Passwords must have a digit.']);
    expect(error.traceId).toBe('00-abc');
  });

  it('falls back to a friendly message when the body is not problem details', () => {
    const error = ApiError.fromResponse(502, '<html>Bad gateway</html>', 'Something went wrong');

    expect(error.code).toBe('http-502');
    expect(error.message).toBe('Something went wrong');
    expect(error.allMessages).toEqual(['Something went wrong']);
  });

  it('marks unreachable server errors as network errors', () => {
    expect(ApiError.fromResponse(0, null, 'offline').code).toBe('network-error');
  });
});
