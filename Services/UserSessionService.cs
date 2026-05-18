using EventEase.Models;

namespace EventEase.Services
{
    /// <summary>
    /// Scoped service that tracks the current user session and their event registrations.
    /// Scoped lifetime means one instance per browser tab in Blazor WebAssembly.
    /// </summary>
    public class UserSessionService
    {
        // Currently signed-in user (null = no active session)
        public RegistrationModel? CurrentUser { get; private set; }

        // All event IDs the current user has registered for
        private readonly List<int> _registeredEventIds = new();

        public IReadOnlyList<int> RegisteredEventIds => _registeredEventIds.AsReadOnly();

        public bool IsLoggedIn => CurrentUser is not null;

        /// <summary>Raised whenever session state changes so components can re-render.</summary>
        public event Action? OnChange;

        /// <summary>
        /// Records a registration for the given event and establishes the session user
        /// the first time a registration is submitted.
        /// </summary>
        public void Register(RegistrationModel registration)
        {
            CurrentUser = new RegistrationModel
            {
                FullName = registration.FullName,
                Email = registration.Email,
                EventId = registration.EventId
            };

            if (!_registeredEventIds.Contains(registration.EventId))
                _registeredEventIds.Add(registration.EventId);

            NotifyStateChanged();
        }

        /// <summary>Returns true if the current user is already registered for this event.</summary>
        public bool IsRegisteredFor(int eventId) =>
            _registeredEventIds.Contains(eventId);

        /// <summary>Clears the session (sign out).</summary>
        public void ClearSession()
        {
            CurrentUser = null;
            _registeredEventIds.Clear();
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
