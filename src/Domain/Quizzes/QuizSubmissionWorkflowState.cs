namespace Domain.Quizzes;

public enum QuizSubmissionWorkflowState
{
    Untaken = 1,
    PendingReview = 2,
    Complete = 3,
    SettingsOnly = 4,
    Preview = 5
}
