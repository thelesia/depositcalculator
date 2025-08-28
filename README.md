# Deposit Calculator

Test task for Quipu

## Run instructions
1. The project should be built with Visual Studio 2022.
2. The project should be run in the reqular way.

The datasource was switched to a predefiled source created with reqular .NET lists.

It has the only window to enter required data.

## Project using
A user should change the requested values:
- deposit amount, 
- term (in months), 
- interest payment method (capitalization or monthly payout), 
- currency

The user can change currency and interest payment method through an item selecting from the list.

Interest rate cannot be changed and provided as a read-only field.

Min and Max restriction are provided. For expample, the max value for deposit duration is 36 (months).

## Result displaying
Once any value is changed an expected result is changed.
It is displayed in an 'Expected income' field with is the last one on the user interface.
It is implemeted as a read-only field.


