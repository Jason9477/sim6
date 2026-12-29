# CompanyKept

- Assets/Scripts/Office/CompanyKept.cs: notes who stood and talked with whom.
- Every two seconds it reads each worker's Info: when activity is "talk" and partner is set, both people are noted as having talked with each other.
- Initialize(OfficeFloor) is called like OfficeSocial does; With(id) returns "With Jay and Tina", or "" when alone.
- Connection: the boss-side code calls Initialize with the floor, then With(id) for any speech bubble or panel that shows company.
- Not sure: the notes are never cleared, so they cover the whole session, not only the last office hour.
- Not sure: I only count activity "talk", not "visit".
- Not sure: the five old files in Assets/Editor/City are still on my branch; I did not delete them because this job is one new file only.
