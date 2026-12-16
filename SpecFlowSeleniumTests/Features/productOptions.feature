Feature: Product Options
  As a customer, I want to select required options (such as size, color, radio choices, or date selectors) on the product page,
  So that I can customize my order correctly before purchasing.

  @PRAC-3 @TC-01
  Scenario: Choosing the required size option lets the product be added to the cart
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user selects "Large (+$20.00)" from the "Size" option
    And user adds the product to the cart
    Then the cart success notification should read "Success: You have added Apple Cinema 30" to your shopping cart!"
    And no option validation error should be shown

  @PRAC-3 @TC-02
  Scenario: Adding to the cart without choosing the required size shows an inline error
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user adds the product to the cart
    Then the product should not be added to the cart
    And the "Size" option should show the validation error "Size required!"

  @PRAC-3 @TC-03 @TC-07
  Scenario Outline: Choosing a size option updates the displayed price by its surcharge
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user selects "<option>" from the "Size" option
    Then the displayed product price should be "<price>"

    Examples:
      | option          | price    |
      | Large (+$20.00) | $142.00  |
      | Small (-$15.20) | $106.80  |

  @PRAC-3 @TC-04
  Scenario: An out of stock product states its availability as out of stock
    Given user in any page of the website
    When user navigates to the "MacBook Air" product page
    Then the product availability should be "Out Of Stock"
    And the availability "Out Of Stock" should be shown as a highlighted badge

  @PRAC-3 @TC-05
  Scenario: The Add to Cart button of an out of stock product is disabled
    Given user in any page of the website
    When user navigates to the "MacBook Air" product page
    Then the add to cart button should be disabled

  @PRAC-3 @TC-12
  Scenario: The Add to Cart button of an out of stock product is relabelled as out of stock
    Given user in any page of the website
    When user navigates to the "MacBook Air" product page
    Then the add to cart button should be labelled "Out Of Stock"

  @PRAC-3 @TC-13
  Scenario: Clicking Add to Cart on an out of stock product does not add it to the cart
    Given user in any page of the website
    When user navigates to the "MacBook Air" product page
    And user adds the product to the cart
    Then the cart success notification "Success: You have added MacBook Air to your shopping cart!" should not be shown
    When user opens the shopping cart page
    Then the shopping cart should not list "MacBook Air"

  @PRAC-3 @TC-06
  Scenario: Choosing the size after the validation error lets the product be added
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user adds the product to the cart
    Then the "Size" option should show the validation error "Size required!"
    When user selects "Large (+$20.00)" from the "Size" option
    And user adds the product to the cart
    Then the cart success notification should read "Success: You have added Apple Cinema 30" to your shopping cart!"
    And no option validation error should be shown

  @PRAC-3 @TC-08
  Scenario: Switching to another size option recalculates the price from the base price
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user selects "Large (+$20.00)" from the "Size" option
    Then the displayed product price should be "$142.00"
    When user selects "Small (+$14.00)" from the "Size" option
    Then the displayed product price should be "$136.00"
    And the displayed product price should not be "$156.00"

  @PRAC-3 @TC-09
  Scenario: Returning the size option to its placeholder restores the base price
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user selects "Large (+$20.00)" from the "Size" option
    Then the displayed product price should be "$142.00"
    When user selects "--- Please Select ---" from the "Size" option
    Then the displayed product price should be "$122.00"

  @PRAC-3 @TC-10
  Scenario: The chosen size is recorded against the product in the cart
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user selects "Large (+$20.00)" from the "Size" option
    And user adds the product to the cart
    And user opens the shopping cart page
    Then the cart should list the product with the option "Size: Large"

  @PRAC-3 @TC-11
  Scenario: The quantity field refuses a non numeric value
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user selects "Large (+$20.00)" from the "Size" option
    And user enters "abc" as the quantity
    Then the quantity field should not accept "abc"

  @PRAC-3 @TC-14
  Scenario: The cart charges the option surcharge in the Unit Price
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user selects "Large (+$20.00)" from the "Size" option
    And user adds the product to the cart
    And user opens the shopping cart page
    Then the cart line of the product should show a Unit Price of "$142.00"

  @PRAC-3 @TC-15
  Scenario: Two different size options of the same product are kept as separate cart lines
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user selects "Large (+$20.00)" from the "Size" option
    And user adds the product to the cart
    And user selects "Small (+$14.00)" from the "Size" option
    And user adds the product to the cart
    And user opens the shopping cart page
    Then the cart should list the product on separate lines with the options "Size: Large" and "Size: Small"

  @PRAC-3 @TC-16
  Scenario: The same size option added twice is merged into one cart line
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user selects "Large (+$20.00)" from the "Size" option
    And user enters "1" as the quantity
    And user adds the product to the cart
    And user enters "1" as the quantity
    And user adds the product to the cart
    And user opens the shopping cart page
    Then the cart should list the product on a single line with the option "Size: Large" and quantity "2"

  @PRAC-3 @TC-17
  Scenario: The line Total of an option product added twice is its quantity times its Unit Price
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user selects "Large (+$20.00)" from the "Size" option
    And user enters "1" as the quantity
    And user adds the product to the cart
    And user enters "1" as the quantity
    And user adds the product to the cart
    And user opens the shopping cart page
    Then the cart should list the product on a single line with the option "Size: Large" and quantity "2"
    And the cart line Total of the product should be its quantity times its Unit Price

  @PRAC-3 @TC-18
  Scenario: An in stock product does not state its availability as out of stock
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    Then the product availability should not be "Out Of Stock"

  @PRAC-3 @TC-19
  Scenario: The story's own Apple Cinema 30 product offers a selectable size
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30 product_id=42" product page
    Then the "Size" option should offer at least one selectable value

  @PRAC-3 @TC-20 @TC-21
  Scenario Outline: Adding an option product with a zero or negative quantity
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user selects "Large (+$20.00)" from the "Size" option
    And user enters "<quantity>" as the quantity
    And user adds the product to the cart
    And the shopper opens the cart page
    Then the store's handling of quantity "<quantity>" should match the answer to Open question 7

    Examples:
      | quantity |
      | 0        |
      | -1       |

  @PRAC-3 @TC-22
  Scenario: The chosen size stays on the cart line after the cart page is refreshed
    Given user in any page of the website
    When user navigates to the "Apple Cinema 30" product page
    And user selects "Large (+$20.00)" from the "Size" option
    And user adds the product to the cart
    And user opens the shopping cart page
    And the shopper refreshes the cart page
    Then the cart should list the product with the option "Size: Large"
