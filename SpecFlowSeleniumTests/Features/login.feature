Feature: Account Login
  As a returning customer,
  I want to log in with my email and password, or recover a forgotten password,
  So that I can access my account and order history.

  @PRAC-29 @TC-01
  Scenario: Successful login with a valid registered email and password
    Given user in any page of the website
    And a registered customer account exists
    When user attempts to log in with a valid email address and password
    Then the customer should be signed in and taken to the account page

  @PRAC-29 @TC-02
  Scenario: Login with an unregistered email address shows an error and keeps the customer signed out
    Given user in any page of the website
    When user attempts to log in with an email address that is not registered
    Then the login page should show an error and keep the customer signed out

  @PRAC-29 @TC-03
  Scenario: Forgotten password request for a registered email starts the reset flow
    Given user in any page of the website
    And a registered customer account exists
    When user submits the forgotten password form with a registered email address
    Then the system should start the password reset process for that email address

  @PRAC-29 @TC-04
  Scenario: Continue in the New Customer section opens the registration page
    Given user in any page of the website
    When user clicks continue in the new customer section on the login page
    Then the visitor should be taken to the account registration page

  @PRAC-29 @TC-05
  Scenario: Login attempt with an empty email field is blocked
    Given user in any page of the website
    When user attempts to log in with an empty email address
    Then the login page should show an error and keep the customer signed out

  @PRAC-29 @TC-06
  Scenario: Login attempt with an empty password field is blocked
    Given user in any page of the website
    When user attempts to log in with an empty password
    Then the login page should show an error and keep the customer signed out

  @PRAC-29 @TC-07
  Scenario: Login with a registered email and an incorrect password shows an error
    Given user in any page of the website
    And a registered customer account exists
    When user attempts to log in with a registered email address and an incorrect password
    Then the login page should show an error and keep the customer signed out

  @PRAC-29 @TC-08
  Scenario: Forgotten password request for an unregistered email
    Given user in any page of the website
    When user submits the forgotten password form with an email address that is not registered
    Then the forgotten password page should show that no account matches that email address

  @PRAC-29 @TC-09
  Scenario: Failed login attempt retains the entered email address
    Given user in any page of the website
    And a registered customer account exists
    When user attempts to log in with a registered email address and an incorrect password
    Then the email address field should still contain the value that was entered
