using PersonalAccount.Domain;



var msg = new WelcomeMessage();
msg.Print();


while (true)
{
    await Task.Delay(TimeSpan.FromHours(1));
}

