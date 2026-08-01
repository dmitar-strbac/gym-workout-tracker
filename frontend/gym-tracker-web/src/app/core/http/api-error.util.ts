import { HttpErrorResponse } from '@angular/common/http';
import { ApiProblemDetails } from './api-problem-details.model';

const DEFAULT_ERROR_MESSAGE =
  'Something went wrong. Please try again.';

export function getApiErrorMessage(
  error: unknown,
  fallbackMessage = DEFAULT_ERROR_MESSAGE,
): string {
  if (!(error instanceof HttpErrorResponse)) {
    return fallbackMessage;
  }

  if (error.status === 0) {
    return 'Unable to connect to the server. Please check that the API is running.';
  }

  const problemDetails = getProblemDetails(error);

  const validationMessage =
    getFirstValidationMessage(problemDetails?.errors);

  if (validationMessage) {
    return validationMessage;
  }

  if (problemDetails?.detail) {
    return problemDetails.detail;
  }

  if (typeof error.error === 'string' && error.error.trim()) {
    return error.error;
  }

  return fallbackMessage;
}

function getProblemDetails(
  error: HttpErrorResponse,
): ApiProblemDetails | null {
  if (
    typeof error.error !== 'object' ||
    error.error === null ||
    Array.isArray(error.error)
  ) {
    return null;
  }

  return error.error as ApiProblemDetails;
}

function getFirstValidationMessage(
  errors: Record<string, string[]> | undefined,
): string | null {
  if (!errors) {
    return null;
  }

  for (const messages of Object.values(errors)) {
    const firstMessage = messages.find(
      (message) => message.trim().length > 0,
    );

    if (firstMessage) {
      return firstMessage;
    }
  }

  return null;
}
