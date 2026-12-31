\# Debug Notes - ShopBilling



\## Bug 1: Null Reference Exception

Cause: Coupon was null.

Fix: Used coupon?.ToUpper() to safely handle null values.



\## Bug 2: Incorrect Loop Index

Cause: The loop started at index 1.

Fix: Changed the starting index to 0.



\## Bug 3: Incorrect Discount Condition

Cause: Used > instead of >=.

Fix: Changed the condition to subtotal >= 1000.



\## Bug 4: Integer Division

Cause: 10 / 100 returned 0.

Fix: Changed the calculation to subtotal \* 10 / 100.



\## Bug 5: Incorrect GST Calculation

Cause: GST was calculated before applying the discount.

Fix: Calculated GST after subtracting the discount.



\## Copilot Check

\[Record the explanation from Copilot and how you

verified it using the Visual Studio debugger.]

