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

  @PRAC-29 @TC-10
  Scenario: Logging in with the correct password after four failed attempts signs the customer in
    Given user in any page of the website
    And a registered customer account exists
    When user fails to log in "4" times with an incorrect password and then logs in with the correct password
    Then the customer should be signed in and taken to the account page

  @PRAC-29 @TC-11
  Scenario: The correct password is refused after five failed attempts
    Given user in any page of the website
    And a registered customer account exists
    When user fails to log in "5" times with an incorrect password and then logs in with the correct password
    Then the customer should stay signed out on the login page
    And the login outcome should be recorded for open question "6"

  @PRAC-29 @TC-12
  Scenario: A signed-in customer stays signed in on Order History after a page refresh
    Given user in any page of the website
    And a registered customer account exists
    When user logs in, opens order history from the account page and refreshes the page
    Then the "Order History" heading should be shown before and after the refresh and the customer should still be signed in

  @PRAC-29 @TC-13
  Scenario: The account page asks for a login again after logout and the browser Back button
    Given user in any page of the website
    And a registered customer account exists
    When user logs in, logs out, presses the browser back button and opens the account page
    Then the login page should be shown instead of the account page

  @PRAC-29 @TC-14
  Scenario: A script entered in the email field is not run
    Given user in any page of the website
    When user attempts to log in with a script in the email address
    Then no JavaScript alert should open on the login page
    And the customer should stay signed out on the login page
    And the login outcome should be recorded for open question "10"

  @PRAC-29 @TC-15
  Scenario: The correct password typed in a different letter case is refused
    Given user in any page of the website
    And a registered customer account exists
    When user attempts to log in with the registered email address and the password in a different letter case
    Then the login page should show an error and keep the customer signed out

  @PRAC-29 @TC-16
  Scenario: Logging in with the registered email typed in upper case
    Given user in any page of the website
    And a registered customer account exists
    When user attempts to log in with the registered email address in upper case
    Then the login outcome should be recorded for open question "7"

  @PRAC-29 @TC-17
  Scenario: Logging in with spaces around the registered email
    Given user in any page of the website
    And a registered customer account exists
    When user attempts to log in with spaces around the registered email address
    Then the login outcome should be recorded for open question "7"

  @PRAC-29 @TC-18
  Scenario: The password field masks the characters typed into it
    Given user in any page of the website
    When user types a password into the password field on the login page
    Then the password field should mask the typed characters

  @PRAC-29 @TC-19
  Scenario: The password field is emptied after a failed login attempt
    Given user in any page of the website
    When user attempts to log in with an email address that is not registered
    Then the password field should be empty

  @PRAC-29 @TC-20
  Scenario: A forgotten password request with an empty email is refused
    Given user in any page of the website
    When user submits the forgotten password form with an empty email address
    Then no forgotten password success alert should be shown
    And the forgotten password response should be recorded for open question "9"

  @PRAC-29 @TC-21
  Scenario: A forgotten password request with a malformed email is refused
    Given user in any page of the website
    When user submits the forgotten password form with a malformed email address
    Then no forgotten password success alert should be shown
    And the forgotten password response should be recorded for open question "9"
