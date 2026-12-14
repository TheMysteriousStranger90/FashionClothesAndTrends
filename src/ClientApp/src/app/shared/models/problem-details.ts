/** RFC 9457 problem details as returned by the API, with its `code` and `traceId` extensions. */
export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
  code?: string;
  traceId?: string;
  /** Field errors (validation) as a map, or a flat list of messages (business errors). */
  errors?: Record<string, string[]> | string[];
}

/** Error passed to subscribers by the error interceptor; switch on `code`, show `message`. */
export class ApiError extends Error {
  constructor(
    readonly status: number,
    readonly code: string,
    message: string,
    readonly fieldErrors: Record<string, string[]> = {},
    readonly messages: string[] = [],
    readonly traceId?: string
  ) {
    super(message);
    this.name = 'ApiError';
  }

  get isValidation(): boolean {
    return this.code === 'validation-failed';
  }

  /** Every message the user should see: field errors, error list, or the main message. */
  get allMessages(): string[] {
    const fieldMessages = Object.values(this.fieldErrors).flat();
    if (fieldMessages.length > 0) return fieldMessages;
    if (this.messages.length > 0) return this.messages;
    return [this.message];
  }

  static fromResponse(status: number, body: unknown, fallbackMessage: string): ApiError {
    const problem = isProblemDetails(body) ? body : undefined;
    const errors = problem?.errors;
    const fieldErrors = errors && !Array.isArray(errors) ? errors : {};
    const messages = Array.isArray(errors) ? errors : [];

    return new ApiError(
      status,
      problem?.code ?? (status === 0 ? 'network-error' : `http-${status}`),
      problem?.detail ?? problem?.title ?? fallbackMessage,
      fieldErrors,
      messages,
      problem?.traceId
    );
  }
}

function isProblemDetails(body: unknown): body is ProblemDetails {
  return typeof body === 'object' && body !== null && ('status' in body || 'title' in body || 'code' in body);
}
