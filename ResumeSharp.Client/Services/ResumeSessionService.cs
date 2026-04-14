// ============================================================
// ResumeSessionService.cs
// Project: ResumeSharp.Client
//
// !! TEMPORARY IMPLEMENTATION — DB INTEGRATION REQUIRED !!
//
// Purpose:
// In-memory store for skills parsed from the user's uploaded
// resume. Acts as a lightweight state management layer between
// the Qualifications page (where skills are parsed and cleaned)
// and the Search page (where skills are used for job searching).
//
// Usage:
// Injected into Qualifications.razor and Search.razor.
// Registered as a Singleton in Program.cs so the skill list
// persists across page navigation for the lifetime of the session.
//
// Current State (Temporary):
// Skills are stored only in memory and are lost when the browser
// is refreshed or the app is restarted. This is intentional for
// now as a stand-in until DB integration is complete.
//
// TODO (DB Integration):
// This service is the primary swap point for DB integration on
// the client side. When the DB is ready:
// - SetParsedSkills: Instead of storing in memory, save skills
//   to the DB tied to the active resume record. Also keep a
//   local cache for performance.
// - RemoveParsedSkill: Delete the skill from the DB in addition
//   to removing from the local list.
// - ClearParsedSkills: Clear all skills for the active resume
//   from the DB.
// - Add a LoadSkillsFromDb(resumeId) method that loads the
//   saved skills for a given resume on page load, replacing
//   the need for SetParsedSkills to be called every session.
// - When the user switches active resumes, call LoadSkillsFromDb
//   with the new resume ID to update the skill list.
//
// The OnSkillsChanged event and the rest of the component
// subscription pattern can remain unchanged after DB integration.
// ============================================================

namespace ResumeSharp.Client.Services
{
    public class ResumeSessionService
    {
        // Skills returned from the parser that the user hasn't removed
        private List<string> _parsedSkills = new();

        // Event so components can react when skills change
        public event Action? OnSkillsChanged;

        public IReadOnlyList<string> ParsedSkills => _parsedSkills.AsReadOnly();

        public void SetParsedSkills(List<string> skills)
        {
            _parsedSkills = skills.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            OnSkillsChanged?.Invoke();
        }

        public void RemoveParsedSkill(string skill)
        {
            _parsedSkills.Remove(skill);
            OnSkillsChanged?.Invoke();
        }

        public void ClearParsedSkills()
        {
            _parsedSkills.Clear();
            OnSkillsChanged?.Invoke();
        }

		public void AddMissingSkill(string skill)
		{
			if (!_parsedSkills.Contains(skill))
				_parsedSkills.Add(skill);
			OnSkillsChanged?.Invoke();
		}
    }
}
