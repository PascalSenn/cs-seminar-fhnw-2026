interface LoadingTimerProps {
  loading: boolean;
  startTime: number | null;
  endTime: number | null;
  requestCount: number;
}

export default function LoadingTimer({
  loading,
  startTime,
  endTime,
  requestCount,
}: LoadingTimerProps) {
  const elapsed =
    startTime && endTime ? (endTime - startTime).toFixed(0) : null;

  return (
    <div className="loading-timer">
      {loading && (
        <span className="timer-loading">
          Loading... ({requestCount} requests so far)
        </span>
      )}
      {!loading && elapsed && (
        <span className="timer-done">
          Loaded in {elapsed}ms with {requestCount} REST requests (N+1 cascade)
        </span>
      )}
    </div>
  );
}
