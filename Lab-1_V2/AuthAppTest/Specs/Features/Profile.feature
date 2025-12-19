Feature: User Profile Management
  As an authenticated user
  I want to manage my profile
  So that I can view and update my personal information

Scenario: Successfully retrieve user profile
  Given there is a registered and authenticated user with username "testuser" and password "password"
  When the user requests their profile via GET "/api/profile"
  Then the HTTP status code is 200
  And the response contains "success" equal to true
  And the profile data includes username "testuser"

Scenario: Successfully update profile with valid data
  Given there is a registered and authenticated user with username "testuser2" and password "password"
  When the user updates their profile via PUT "/api/profile" using the following details:
  | NickName  | FirstName | LastName  | DateOfBirth | Sex | Status | PhotoUrl |
  | CoolNick  | TestName  | TestLName | 1990-01-01  | 1   | 1      |          |
  Then the HTTP status code is 200
  And the response contains "success" equal to true
  And the response contains message "Profile successfully updated"

Scenario: Fail to update profile with empty NickName
  Given there is a registered and authenticated user with username "testuser3" and password "password"
 When the user attempts to update profile via PUT "/api/profile" with these details:
  | NickName | FirstName | LastName  | DateOfBirth | Sex | Status | PhotoUrl |
  |          | TestName  | TestLName | 1985-05-05  | 2   | 0      |          |
  Then the HTTP status code is 400
  And the response contains "success" equal to false
  And the response contains message "Nickname is a required"

Scenario: Fail to update profile with invalid characters in NickName
  Given there is a registered and authenticated user with username "testuser4" and password "password"
 When the user updates their profile via PUT "/api/profile" using the following details:
  | NickName  | FirstName | LastName  | DateOfBirth | Sex | Status | PhotoUrl |
  | CoolNick%:  | TestName  | TestLName | 1990-01-01  | 1   | 1      |          |
  Then the HTTP status code is 400
  And the response contains "success" equal to false
  And the response contains message "Nickname contains invalid characters"

Scenario: Unauthorized access to profile endpoint
  When an unauthenticated client requests GET "/api/profile"
  Then the HTTP status code is 401