interface FeedbackBannerProps {
    error: string | null;
    successMessage: string | null;
}

/**
 * Displays dismiss-free error and success status banners at the top of a section.
 */
export function FeedbackBanner({ error, successMessage }: Readonly<FeedbackBannerProps>) {
    return (
        <>
            {error && <div className="alert alert-error">{error}</div>}
            {successMessage && <div className="alert alert-success">{successMessage}</div>}
        </>
    );
}