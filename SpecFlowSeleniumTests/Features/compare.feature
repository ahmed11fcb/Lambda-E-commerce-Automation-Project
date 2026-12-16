Feature: Product Compare
  As a shopper,
  I want to add products to a comparison list and view them side by side,
  So that I can decide between similar items before buying.

  @PRAC-22 @TC-01
  Scenario: Compare page with nothing added shows the empty comparison message
    Given user in any page of the website
    When user opens the compare page from the header Compare icon
    Then the compare page should show the no products to compare message
    And the compare page should offer a continue button

  @PRAC-22 @TC-02
  Scenario: Continue on the empty compare page takes the shopper back to the homepage
    Given user in any page of the website
    When user opens the compare page
    And user clicks continue on the compare page
    Then user should be taken to the store homepage

  @PRAC-22 @TC-03
  Scenario: Adding two products from the listing page reports a comparison count of two
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user selects "100" from the "Show" dropdown
    And user adds "MacBook" to compare from the product listing
    And user adds "MacBook Air" to compare from the product listing
    And user opens the compare page
    Then the compare confirmation after addition "1" should read "Success: You have added MacBook to your product comparison!"
    And the compare confirmation after addition "1" should report "Product Compare (1)"
    And the compare confirmation after addition "2" should report "Product Compare (2)"
    And the comparison table should compare "MacBook" and "MacBook Air" side by side

  @PRAC-22 @TC-04
  Scenario: Adding a product from its own product page reports a comparison count of one
    Given user in any page of the website
    When user navigates to the "MacBook" product page
    And user adds the product to compare from its product page
    And user opens the compare page
    Then the compare confirmation should read "Success: You have added MacBook to your product comparison!"
    And the compare confirmation should report "Product Compare (1)"
    And the comparison table should list only "MacBook"

  @PRAC-22 @TC-05
  Scenario: Compare page shows the compared products side by side with their attribute rows
    Given user in any page of the website
    When user navigates to the "MacBook" product page
    And user adds the product to compare from its product page
    And user navigates to the "MacBook Air" product page
    And user adds the product to compare from its product page
    And user opens the compare page
    Then the comparison table should be headed "Product Details"
    And the comparison table should compare "MacBook" and "MacBook Air" side by side
    And the comparison table should show the rows "Product, Image, Price, Model, Brand, Availability, Rating, Summary, Weight, Dimensions (L x W x H)"
    And the "Price" row should read "$602.00" for "MacBook"
    And the "Price" row should read "$1,202.00" for "MacBook Air"
    And the "Rating" row should show a star strip and "Based on 0 reviews." for every product

  @PRAC-22 @TC-06
  Scenario: A single compared product still renders the comparison table
    Given user in any page of the website
    When user navigates to the "MacBook" product page
    And user adds the product to compare from its product page
    And user opens the compare page
    Then the comparison table should list only "MacBook"
    And the comparison table should show the rows "Product, Image, Price, Model, Brand, Availability, Rating, Summary, Weight, Dimensions (L x W x H)"
    And the compare page should not show the no products to compare message

  @PRAC-22 @TC-07
  Scenario: Products from different categories are compared in the same table
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user selects "100" from the "Show" dropdown
    And user adds "MacBook" to compare from the product listing
    And user adds "Canon EOS 5D" to compare from the product listing
    And user opens the compare page
    Then the comparison table should compare "MacBook" and "Canon EOS 5D" side by side
    And the comparison table should show the rows "Product, Image, Price, Model, Brand, Availability, Rating, Summary, Weight, Dimensions (L x W x H)"
    And the compare page should show no warning

  @PRAC-22 @TC-08
  Scenario: Adding the same product twice leaves a single column in the comparison
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user selects "100" from the "Show" dropdown
    And user adds "MacBook" to compare from the product listing
    And user adds "MacBook" to compare from the product listing
    And user opens the compare page
    Then the compare confirmation should report "Product Compare (1)"
    And the comparison table should list only "MacBook"

  @PRAC-22 @TC-09
  Scenario: A fifth compared product drops the first one and keeps the comparison at four
    Given user in any page of the website
    When user navigates to the "Laptops" category page
    And user selects "100" from the "Show" dropdown
    And user adds "MacBook" to compare from the product listing
    And user adds "MacBook Air" to compare from the product listing
    And user adds "MacBook Pro" to compare from the product listing
    And user adds "Sony VAIO" to compare from the product listing
    And user adds "Canon EOS 5D" to compare from the product listing
    And user opens the compare page
    Then the compare confirmation after addition "4" should report "Product Compare (4)"
    And the compare confirmation should report "Product Compare (4)"
    And the comparison table should list only "MacBook Air, MacBook Pro, Sony VAIO, Canon EOS 5D"
    And the comparison table should not list "MacBook"

  @PRAC-22 @TC-10
  Scenario: Removing a product from the comparison table drops its column
    Given user in any page of the website
    When user navigates to the "MacBook" product page
    And user adds the product to compare from its product page
    And user navigates to the "MacBook Air" product page
    And user adds the product to compare from its product page
    And user opens the compare page
    And user removes "MacBook" from the comparison table
    Then the comparison table should list only "MacBook Air"
    And the comparison table should not list "MacBook"

  @PRAC-22 @TC-11
  Scenario: The comparison table is kept after a refresh of the compare page
    Given user in any page of the website
    When user navigates to the "MacBook" product page
    And user adds the product to compare from its product page
    And user navigates to the "MacBook Air" product page
    And user adds the product to compare from its product page
    And user opens the compare page
    And user refreshes the compare page
    Then the comparison table should compare "MacBook" and "MacBook Air" side by side

  @PRAC-22 @TC-12
  Scenario: The comparison list is kept after navigating to the homepage and back
    Given user in any page of the website
    When user navigates to the "MacBook" product page
    And user adds the product to compare from its product page
    And user navigates to the "MacBook Air" product page
    And user adds the product to compare from its product page
    And user opens the store homepage
    And user opens the compare page from the header Compare icon
    Then the comparison table should compare "MacBook" and "MacBook Air" side by side
    And the compare page should not show the no products to compare message

  @PRAC-22 @TC-13
  Scenario: Adding the same product twice from its product page leaves a single column in the comparison
    Given user in any page of the website
    When user navigates to the "MacBook" product page
    And user adds the product to compare from its product page
    And user adds the product to compare from its product page
    And user opens the compare page
    Then the compare confirmation should report "Product Compare (1)"
    And the comparison table should list only "MacBook"

  @PRAC-22 @TC-14
  Scenario: A fifth product added from its product page drops the first one and keeps the comparison at four
    Given user in any page of the website
    When user opens the product page of "MacBook"
    And user adds the product to compare from its product page
    And user opens the product page of "MacBook Air"
    And user adds the product to compare from its product page
    And user opens the product page of "MacBook Pro"
    And user adds the product to compare from its product page
    And user opens the product page of "Sony VAIO"
    And user adds the product to compare from its product page
    And user opens the product page of "Canon EOS 5D"
    And user adds the product to compare from its product page
    And user opens the compare page
    Then the compare confirmation after addition "4" should report "Product Compare (4)"
    And the compare confirmation should report "Product Compare (4)"
    And the comparison table should list only "MacBook Air, MacBook Pro, Sony VAIO, Canon EOS 5D"
    And the comparison table should not list "MacBook"

  @PRAC-22 @TC-15
  Scenario: A laptop and a camera added from their product pages are compared in the same table
    Given user in any page of the website
    When user opens the product page of "MacBook"
    And user adds the product to compare from its product page
    And user opens the product page of "Canon EOS 5D"
    And user adds the product to compare from its product page
    And user opens the compare page
    Then the comparison table should compare "MacBook" and "Canon EOS 5D" side by side
    And the comparison table should show the rows "Product, Image, Price, Model, Brand, Availability, Rating, Summary, Weight, Dimensions (L x W x H)"
    And the compare page should show no warning

  @PRAC-22 @TC-16
  Scenario: Removing the only compared product brings back the empty comparison message
    Given user in any page of the website
    When user navigates to the "MacBook" product page
    And user adds the product to compare from its product page
    And user opens the compare page
    And user removes "MacBook" from the comparison table
    Then the compare page should show the no products to compare message
    And the compare page should offer a continue button
    And the compare page should not show a comparison table

  @PRAC-22 @TC-17
  Scenario: The Product Compare button in the add-to-compare confirmation opens the compare page
    Given user in any page of the website
    When user navigates to the "MacBook" product page
    And user adds the product to compare from its product page
    And user opens the compare page from the compare confirmation button
    Then the compare page should be headed "Product Comparison"
    And the comparison table should list only "MacBook"

  @PRAC-22 @TC-18
  Scenario: Compare Products in the AddOns Mega-nav menu opens the empty compare page
    Given user in any page of the website
    When user opens the compare page from the Mega-nav "AddOns" menu
    Then the compare page should be headed "Product Comparison"
    And the compare page should show the no products to compare message

  @PRAC-22 @TC-19
  Scenario: A guest's comparison list after logging in is recorded
    Given user in any page of the website
    And a customer account for the compare list is registered and signed out
    When user navigates to the "MacBook" product page
    And user adds the product to compare from its product page
    And user navigates to the "MacBook Air" product page
    And user adds the product to compare from its product page
    And user logs in with the customer account for the compare list
    And user opens the compare page
    Then the comparison list kept after logging in should be recorded for Open question 4
