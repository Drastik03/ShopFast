// This is your test publishable API key.
const stripe = Stripe("pk_test_51Owy8BAtFiZUydMFu5JCiI8K58eFrg0HP45hdOu7Tm7VSKXycRxtReYA3ynt51cIhTPf8yNuNphO1Uhc6kelITCk00ovdg3s4n");

initialize();

// Create a Checkout Session
async function initialize() {
  const fetchClientSecret = async () => {
    const response = await fetch("/create-checkout-session", {
      method: "POST",
    });
    const { clientSecret } = await response.json();
    return clientSecret;
  };

  const checkout = await stripe.initEmbeddedCheckout({
    fetchClientSecret,
  });

  // Mount Checkout
  checkout.mount('#checkout');
}