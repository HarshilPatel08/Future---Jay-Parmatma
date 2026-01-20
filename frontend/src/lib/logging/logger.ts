'use client';

interface LogContext {
  correlationId?: string;
  userId?: string;
  module?: string;
  [key: string]: unknown;
}

class Logger {
  private getContext(): LogContext {
    const context: LogContext = {};

    // Get correlation ID from API client
    if (typeof window !== 'undefined') {
      const apiClient = require('../api/client').apiClient;
      const correlationId = apiClient.getCorrelationId();
      if (correlationId) {
        context.correlationId = correlationId;
      }

      // Get user ID from auth service
      const authService = require('../auth/auth-service').authService;
      const user = authService.getUser();
      if (user) {
        context.userId = user.id;
      }
    }

    return context;
  }

  private formatMessage(level: string, message: string, context?: LogContext): void {
    const logContext = { ...this.getContext(), ...context };
    const logEntry = {
      timestamp: new Date().toISOString(),
      level,
      message,
      ...logContext,
    };

    // In development, log to console
    if (process.env.NODE_ENV === 'development') {
      console.log(`[${level}]`, message, logContext);
    }

    // In production, send to logging service
    // TODO: Send to logging service (e.g., LogRocket, Sentry, etc.)
    // logToService(logEntry);
  }

  info(message: string, context?: LogContext): void {
    this.formatMessage('INFO', message, context);
  }

  warn(message: string, context?: LogContext): void {
    this.formatMessage('WARN', message, context);
  }

  error(message: string, error?: Error, context?: LogContext): void {
    const errorContext = {
      ...context,
      error: {
        message: error?.message,
        stack: error?.stack,
        name: error?.name,
      },
    };
    this.formatMessage('ERROR', message, errorContext);
  }

  debug(message: string, context?: LogContext): void {
    if (process.env.NODE_ENV === 'development') {
      this.formatMessage('DEBUG', message, context);
    }
  }
}

export const logger = new Logger();


