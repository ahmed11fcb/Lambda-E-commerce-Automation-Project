Feature: Product Reviews
  As a verified or returning customer,
  I want to write a text review and give a 1-to-5 star rating on a product page,
  So that I can share my feedback with other shoppers and help them make purchasing decisions.

  @PRAC-4 @TC-01
  Scenario: Submitting a valid name review and star rating shows the pending approval confirmation
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters "Automated test review. Please ignore this entry." as the review text
    And user selects the "5" star rating
    And user submits the review
    Then the review success notification "Thank you for your review. It has been submitted to the webmaster for approval." should be shown

  @PRAC-4 @TC-02
  Scenario: A review text shorter than the minimum length is rejected
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters "Automated QA test review" as the review text
    And user selects the "5" star rating
    And user submits the review
    Then the "Your Review" review field should show the error "Review Text must be between 25 and 1000 characters!"
    And no review confirmation should be shown

  @PRAC-4 @TC-03
  Scenario: Submitting without choosing a star rating is rejected
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters "Automated test review. Please ignore this entry." as the review text
    And user leaves the star rating unselected
    And user submits the review
    Then the review form should show the warning "Warning: Please select a review rating!"
    And no review confirmation should be shown

  @PRAC-4 @TC-04
  Scenario: A newly submitted review is held for approval and is not listed yet
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters "Automated test review. Please ignore this entry." as the review text
    And user selects the "5" star rating
    And user submits the review
    Then the review success notification "Thank you for your review. It has been submitted to the webmaster for approval." should be shown
    When user reloads the product page
    Then the review list should still show "Be the first to write a review for this product."
    And the review count should still be "0 reviews"

  @PRAC-4 @TC-05
  Scenario: A review text of exactly the minimum length is accepted
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters "Automated QA test review." as the review text
    And user selects the "5" star rating
    And user submits the review
    Then the review success notification "Thank you for your review. It has been submitted to the webmaster for approval." should be shown

  @PRAC-4 @TC-06
  Scenario: A review text of exactly the maximum length is accepted
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters a review text of "1000" characters
    And user selects the "5" star rating
    And user submits the review
    Then the review success notification "Thank you for your review. It has been submitted to the webmaster for approval." should be shown

  @PRAC-4 @TC-07
  Scenario: A review text longer than the maximum length is rejected
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters a review text of "1001" characters
    And user selects the "5" star rating
    And user submits the review
    Then the "Your Review" review field should show the error "Review Text must be between 25 and 1000 characters!"
    And the review text field should hold all "1001" characters

  @PRAC-4 @TC-08
  Scenario: An empty review name is rejected
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "" as the review name
    And user enters "Automated test review. Please ignore this entry." as the review text
    And user selects the "5" star rating
    And user submits the review
    Then the "Your Name" review field should show the error "Review Name must be between 3 and 25 characters!"
    And no review confirmation should be shown

  @PRAC-4 @TC-09
  Scenario: Choosing the zero rating control counts as no rating at all
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters "Automated test review. Please ignore this entry." as the review text
    And user selects the "0" star rating
    And user submits the review
    Then the review form should show the warning "Warning: Please select a review rating!"

  @PRAC-4 @TC-10 @TC-14
  Scenario Outline: A review is accepted across the star rating range
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters "Automated test review. Please ignore this entry." as the review text
    And user selects the "<rating>" star rating
    And user submits the review
    Then the review success notification "Thank you for your review. It has been submitted to the webmaster for approval." should be shown

    Examples:
      | rating |
      | 1      |
      | 3      |

  @PRAC-4 @TC-11
  Scenario: A successful submission clears the review form
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters "Automated test review. Please ignore this entry." as the review text
    And user selects the "5" star rating
    And user submits the review
    Then the review success notification "Thank you for your review. It has been submitted to the webmaster for approval." should be shown
    And the review form should be cleared

  @PRAC-4 @TC-12 @TC-16
  Scenario Outline: A review name outside the allowed length range is rejected
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "<name>" as the review name
    And user enters "Automated test review. Please ignore this entry." as the review text
    And user selects the "5" star rating
    And user submits the review
    Then the "Your Name" review field should show the error "Review Name must be between 3 and 25 characters!"

    Examples:
      | name                       |
      | QA                         |
      | QA Bot Automated Name 26ch |

  @PRAC-4 @TC-13
  Scenario: Only the missing rating warning is shown when every field is invalid
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "" as the review name
    And user enters "x" as the review text
    And user leaves the star rating unselected
    And user submits the review
    Then the review form should show the warning "Warning: Please select a review rating!"
    And exactly one warning should be shown on the review form

  @PRAC-4 @TC-17
  Scenario: A review text made only of spaces is submitted pending a decision on whitespace
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters "                         " as the review text
    And user selects the "5" star rating
    And user submits the review
    Then the outcome of the whitespace-only review should be recorded for Open question 10

  @PRAC-4 @TC-18
  Scenario: An empty review text is rejected
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters "" as the review text
    And user selects the "5" star rating
    And user submits the review
    Then the "Your Review" review field should show the error "Review Text must be between 25 and 1000 characters!"
    And no review confirmation should be shown

  @PRAC-4 @TC-19
  Scenario: A too-short review text corrected and resubmitted is accepted
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters "Automated QA test review" as the review text
    And user selects the "5" star rating
    And user submits the review
    Then the "Your Review" review field should show the error "Review Text must be between 25 and 1000 characters!"
    When user appends "." to the review text
    And user submits the corrected review
    Then the corrected review should be confirmed with "Thank you for your review. It has been submitted to the webmaster for approval."
    And the "Your Review" review field should show no error

  @PRAC-4 @TC-20
  Scenario: A signed-in customer can submit a review
    Given user in any page of the website
    And user is logged in to the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters "Automated test review. Please ignore this entry." as the review text
    And user selects the "5" star rating
    And user submits the review
    Then the review success notification "Thank you for your review. It has been submitted to the webmaster for approval." should be shown

  @PRAC-4 @TC-21
  Scenario: A review text of exactly the minimum length with a multibyte character is accepted
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters "Automated QA tést review." as the review text
    And user selects the "5" star rating
    And user submits the review
    Then the review success notification "Thank you for your review. It has been submitted to the webmaster for approval." should be shown

  @PRAC-4 @TC-22
  Scenario: A review text of exactly the maximum length with a multibyte character is accepted
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "QA Bot" as the review name
    And user enters a review text of "1000" characters with its first "e" replaced by "é"
    And user selects the "5" star rating
    And user submits the review
    Then the review success notification "Thank you for your review. It has been submitted to the webmaster for approval." should be shown

  @PRAC-4 @TC-24 @TC-25
  Scenario Outline: A review name at the allowed length limits is accepted
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "<name>" as the review name
    And user enters "Automated test review. Please ignore this entry." as the review text
    And user selects the "5" star rating
    And user submits the review
    Then the review success notification "Thank you for your review. It has been submitted to the webmaster for approval." should be shown

    Examples:
      | name                      |
      | QAB                       |
      | QA Bot Automated Name 25c |

  @PRAC-4 @TC-26
  Scenario: HTML markup typed into the review name is shown back as plain text
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user opens the review form from the "Reviews" tab
    And user enters "<b>QA</b> Bot" as the review name
    And user enters "<i>Automated test review</i> please ignore." as the review text
    And user selects the "3" star rating
    And user submits the review
    Then the "Your Name" review field should still show "<b>QA</b> Bot" as plain text
