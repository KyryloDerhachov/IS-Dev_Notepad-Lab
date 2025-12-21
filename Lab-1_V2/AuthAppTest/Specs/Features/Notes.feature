Feature: Working with personal notes
  A logged-in account
  Needs endpoints for handling note records
  To store and maintain textual entries

Scenario: Fetching all notes belonging to the current account
  Given an account is created and authorized with login "notes_user_a" and secret "password"
  And at least one note entry exists for this account with heading "Sample title"
  When a request is sent to retrieve notes using GET "/api/notes"
  Then server responds with status 200
  And payload contains success set to true

Scenario: Adding a new note with valid information
  Given an account is created and authorized with login "notes_user_b" and secret "password"
  When a note creation request is sent to POST "/api/notes" containing:
    | Title | Content |
    | New entry | Some text |
  Then server responds with status 201
  And payload contains success set to true

Scenario: Attempt to add a note without specifying a title
  Given an account is created and authorized with login "notes_user_c" and secret "password"
  When a note creation request is sent to POST "/api/notes" containing:
    | Title | Content |
    |  | Text without title |
  Then server responds with status 400
  And payload contains success set to false
  And payload includes message "Title is required"

Scenario: Requesting notes endpoint without authentication token
  When a client without credentials calls GET "/api/notes"
  Then server responds with status 401
