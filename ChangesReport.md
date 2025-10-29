Hello Teacher I changed and realized few mistakes that broke Solid Principles.

1. Like Forexample First i realized that there is NO any DI Container which Brokes Solid => D principle 
Dependency Inversion we can not use some class Directly inside another it makes code Taugh Coupling so that i fix using DI.

2. Second i saw that inside Controller there a lot of Thing one class should so Only One job inside Controller there is Bussiness Logic 
which breaking Solid => S, Single Responsibility rule and to fix i move Bussiness Logic to OrderService class and just call it using DI

3. Also i update Bussiness logic i move every Validations inside Controller to BussinessService because it is responsible for Validations
and just call it inside Controller to make it simple and Apply Single Responsibility Rule. 

4. As well as i created Interfaces to make DI like IOrderService and IDataService and add it to Di in Program.cs 





