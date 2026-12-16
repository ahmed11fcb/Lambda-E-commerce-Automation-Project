Feature: Account Registration
  As a new visitor,
  I want to create a customer account,
  So that I can check out faster and track my orders on future visits.

  @PRAC-28 @TC-01
  Scenario: Registering with all required fields and an accepted Privacy Policy creates the account
    Given user in any page of the website
    When user navigates to the register account page
    And user registers with valid account details and accepts the privacy policy
    Then the account should be created and the visitor should be taken to the account success page

  @PRAC-28 @TC-02
  Scenario: Submitting without accepting the Privacy Policy blocks registration
    Given user in any page of the website
    When user navigates to the register account page
    And user registers with valid account details without accepting the privacy policy
    Then registration should be blocked and the visitor should be prompted to accept the privacy policy

  @PRAC-28 @TC-03
  Scenario: A telephone number without a country code shows the validation message
    Given user in any page of the website
    When user navigates to the register account page
    And user registers with a telephone number that has no country code
    Then the registration form should show the validation message "Enter valid phone number with country code!"

  @PRAC-28 @TC-05 @TC-06 @TC-07 @TC-08 @TC-09 @TC-10
  Scenario Outline: Missing a required field blocks registration
    Given user in any page of the website
    When user navigates to the register account page
    And user registers leaving "<field>" empty
    Then registration should be blocked and "<field>" should be flagged as required

    Examples:
      | field             |
      | First Name       |
      | Last Name        |
      | E-Mail           |
      | Telephone        |
      | Password         |
      | Password Confirm |

  @PRAC-28 @TC-11
  Scenario: Password and Password Confirm mismatch blocks registration
    Given user in any page of the website
    When user navigates to the register account page
    And user registers with mismatched password and password confirm values
    Then registration should be blocked and the passwords should be flagged as not matching

  @PRAC-28 @TC-12
  Scenario: An invalid e-mail format blocks registration
    Given user in any page of the website
    When user navigates to the register account page
    And user registers with an invalid e-mail format
    Then registration should be blocked and the e-mail address should be flagged as invalid

  @PRAC-28 @TC-13
  Scenario: Registering with an e-mail address already in use blocks registration
    Given user in any page of the website
    When user navigates to the register account page
    And user registers with an e-mail address that is already registered
    Then registration should be blocked and the visitor should be told the e-mail address is already registered

  @PRAC-28 @TC-04 @TC-14
  Scenario Outline: Choosing a newsletter subscription option controls whether the account subscribes
    Given user in any page of the website
    When user navigates to the register account page
    And user registers with valid account details and selects "<newsletterChoice>" for the newsletter subscription
    Then the account should be created "<subscriptionState>" a newsletter subscription

    Examples:
      | newsletterChoice | subscriptionState |
      | No               | without            |
      | Yes              | with               |

  @PRAC-28 @TC-15
  Scenario: A password shorter than the minimum allowed length is rejected
    Given user in any page of the website
    When user navigates to the register account page
    And user registers with a single-character password
    Then registration should be blocked and the password should be flagged as too short

  @PRAC-28 @TC-16
  Scenario: The newsletter Yes/No radio's default selection on page load
    Given user in any page of the website
    When user navigates to the register account page
    Then no newsletter subscription option should be selected by default

  @PRAC-28 @TC-17 @TC-20 @TC-21
  Scenario Outline: A value outside its allowed length blocks registration
    Given user in any page of the website
    When user navigates to the register account page
    And user registers with "<value>" in "<field>"
    Then registration should be blocked and "<field>" should show the message "<message>"

    Examples:
      | field      | value                                     | message                                         |
      | Password   | Pass1                                     | Password must be between 6 and 40 characters!   |
      | Password   | Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!A | Password must be between 6 and 40 characters!   |
      | First Name | AbcdefghijAbcdefghijAbcdefghijAbc         | First Name must be between 1 and 32 characters! |

  @PRAC-28 @TC-18 @TC-19
  Scenario Outline: A password at the edge of the allowed length is accepted
    Given user in any page of the website
    When user navigates to the register account page
    And user registers with "<value>" in "Password"
    Then the registration form should not flag "Password" with the message "Password must be between 6 and 40 characters!"

    Examples:
      | value                                    |
      | Pass12                                   |
      | Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1!Aa1! |
