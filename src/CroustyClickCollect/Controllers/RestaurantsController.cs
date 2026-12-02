using CroustyClickCollect.Data;
using CroustyClickCollect.Models;
using CroustyClickCollect.Services;
using Microsoft.AspNetCore.Mvc;

namespace CroustyClickCollect.Controllers;

/// <summary>
/// La page « Nos restaurants » (V3).
/// </summary>
public class RestaurantsController : Controller
{
    private readonly RestaurantRepository _restaurants;

    public RestaurantsController(RestaurantRepository restaurants)
    {
        _restaurants = restaurants;
    }

    // Adresse : /Restaurants
<<<<<<< HEAD
    public IActionResult Index()
    {
        List<Restaurant> restaurants = _restaurants.GetTous();

        TimeSpan maintenant = DateTime.Now.TimeOfDay;

        foreach (Restaurant restaurant in restaurants)
        {
            restaurant.EstOuvertMaintenant = HorairesService.EstOuvert(
                restaurant.HeureOuverture, restaurant.HeureFermeture, maintenant);
        }

   public IActionResult Index()
{
    List<Restaurant> restaurants = _restaurants.GetTous();

    TimeSpan maintenant = DateTime.Now.TimeOfDay;

 TODO-S2-04
    foreach (Restaurant restaurant in restaurants)
    {
        restaurant.EstOuvertMaintenant = HorairesService.EstOuvert(
            restaurant.HeureOuverture, restaurant.HeureFermeture, maintenant);
    
>>>>>>> e7f57e8dbb2883362852655565d15fdc83636830

        return View(restaurants);
<<<<<<< HEAD
=======
        main
>>>>>>> e7f57e8dbb2883362852655565d15fdc83636830
    }
}