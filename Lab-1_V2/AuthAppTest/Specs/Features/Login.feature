Feature: User Authentication
  As an unregistered or registered user
  I want to be able to log in to the system
  So that I can access protected resources



Scenario: Successful login with valid credentials
  Given a user exists with username testuser and password password
  When I send a POST request to /api/auth/login with the following data:
    | username  | password  |
    | testuser  | password  |
  Then the response status code should be 200
  And the response body should contain success: true

Scenario: Failed login wrong password
  Given a user exists with username testuser and password password
  When I send a POST request to /api/auth/login with the following data:
    | username  | password   |
    | testuser  | wrongpass  |
  Then the response status code should be 401
  And the response body should contain an error field with text containing Wrong