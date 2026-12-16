int i=0;
string number_list = "";
/*
for(i = start value; finish condition; i++, i--, i+=2 ...)
{
    process
}
*/
for (i = 0; i <= 9; i++){
    if (i == 9){
        number_list += string.Format("{0}", i);
    }
    else{
        number_list += string.Format("{0},", i);
    }
}
Console.WriteLine("Numbers:{0}", number_list);
Console.WriteLine("Press enter to close...");
Console.ReadKey();
/* Output:
Numbers:0,1,2,3,4,5,6,7,8,9
Press enter to close...
*/
