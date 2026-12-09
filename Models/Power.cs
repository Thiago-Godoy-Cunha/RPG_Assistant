using RPG_Assistant.Enums;
namespace RPG_Assistant.Models;
public record ClassPower(
    ClassPowerType Id,          
    string Name,                
    ClassType AssociatedClass,  
    string Description,         
    string Requirements         
);
public record Power(
    PowerType Id,          
    string Name,                
    string Description,         
    string Requirements         
);