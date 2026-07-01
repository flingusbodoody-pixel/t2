//---------------------------------------------------------------------------------------------------------
//new function that allows for multiple generators to act as they should if %25 or more of the generators are destroyed there will
// be no power to the simgroup - Thank ZOD for the idea a long time ago. - Lagg... 4/9/09


function powerSimgroup(%simgroup)
{
   %howMany = 0;
   %notWorking = 0;
   %count = %simgroup.getCount();

   for (%i = 0; %i < %count; %i++)
   {
      %obj = %simGroup.getObject(%i);
      if (%obj.getDataBlock().className $= "Generator")
      {

         //how many gen objects in simgroup?
         %howMany ++;

         //how many are disabled
         if (%obj.isDisabled())
            %notWorking ++;

      }
   }

   //the total number of Generators/Solar  Panels

   echo("function countGens - Total # = " @ %howMany);
   echo("function countGens - disabled # = " @ %notWorking);

   if (%notWorking > %howMany/4)
   {
      %simgroup.setDamageLevel(2.5);
   }
   else
   {
      %simgroup.setDamageLevel(0);
   }
}

//--------------------------------------------------------------------------------------------
