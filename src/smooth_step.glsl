// Filter an input value to perform a smooth step. This function should be a
// cubic polynomial with smooth_step(0) = 0, smooth_step(1) = 1, and zero first
// derivatives at f=0 and f=1. 
//
// Inputs:
//   f  input value
// Returns filtered output value
float smooth_step( float f)
{
  /////////////////////////////////////////////////////////////////////////////
  // Replace with your code 
  float f2 = f * f;
  float f3 = f * f * f;
  return 3.0 * f2 - 2.0 * f3;
  /////////////////////////////////////////////////////////////////////////////
}

vec3 smooth_step( vec3 f)
{
  /////////////////////////////////////////////////////////////////////////////
  // Replace with your code 
  vec3 f2 = f * f;
  vec3 f3 = f * f * f;
  return 3.0 * f2 - 2.0 * f3;
  /////////////////////////////////////////////////////////////////////////////
}
