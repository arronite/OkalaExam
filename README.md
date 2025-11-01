# Technical Assessment – Arya Shirazi

## How much time did you spend on this task?

i spent around 4 hours give or take to complete this task with breaks

## if you had more time what improvements or additions would you make?

if the app is going to be more complicated i'd use Automapper for readability of the dto's and i'd add Logging for better understanding of the functionality so that debugging becomes more fluent and also i'd add integration test so that the system works accurately.

## what is the most useful feature recently added to your favorite programming language please include a code snippet to demonstrate how you use it.

can't say i have a favorite language but the one i've worked most with is typescript and decorations although not officially being added but is one of the best features that is in its early development stages. it uses metadata and reflection similar to dotnet ecosystem to add below is an example:

```typescript
function LogExecutionTime(
  target: any,
  propertyKey: string,
  descriptor: PropertyDescriptor
) {
  const originalMethod = descriptor.value;

  descriptor.value = function (...args: any[]) {
    const start = performance.now();
    const result = originalMethod.apply(this, args);
    const end = performance.now();
    console.log(`⏱ ${propertyKey} took ${(end - start).toFixed(2)} ms`);
    return result;
  };

  return descriptor;
}

class ExampleService {
  @LogExecutionTime
  heavyComputation() {
    let total = 0;
    for (let i = 0; i < 1_000_000; i++) {
      total += Math.sqrt(i);
    }
    return total;
  }
}

const service = new ExampleService();
service.heavyComputation();
```

## How do you identify and diagnose a performance issue in a production enviroment? have you done this before?

i certainly have we had a system which was to display informations using websockets in real time so performance was essential. i used benchmarks in rider ide and also looked at queries time so i could find where it lacked and for this reason i decided to use pooling for database connection dividing read and write queries using AsNoTracking and managed services lifeTime correctly using transient scoped and singletons

## what's the last technical book you read or technical conference you attended? what did you learn from it?

last techbook i read was clrs the algorithm book i used it as a handbook for learning performant algorithms and i usually tend to spend some time reading the documents of the frameworks for deep understanding. and of course i have learned to optimize algorithms as much as i could.

## What's you opinion about this technical test?

although the test was quite enjoyable specially the coding part, i believe face to face tests are more efficient specially when the participant can learn from the interviewer and grow to become better developer.

## Please describe yourself using JSON format?

```json
{
  "firstName": "arya",
  "lastName": "shirazi",
  "Stack": ["dotnet", "react"],
  "age": 25,
  "employmentStatus": "employed",
  "yoe": 2
}
```
